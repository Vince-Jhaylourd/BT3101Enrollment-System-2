
using System;
using System.Collections.Generic;
using BusinessLogic;
using Microsoft.Data.Sqlite;
using Model;

namespace BusinessLogic.Repository
{
    public class PaymentRepository
    {
        private readonly SQLiteDatabase _database;

        public PaymentRepository()
        {
            _database = new SQLiteDatabase();
            _database.InitializeDatabase();
        }

        // GET LATEST ASSESSMENT ID
        public int GetAssessmentId(int studentId)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT a.AssessmentId
                    FROM Assessments a
                    INNER JOIN Enrollments e
                        ON a.EnrollmentId = e.EnrollmentId
                    WHERE e.StudentId = @StudentId
                    ORDER BY a.AssessmentId DESC
                    LIMIT 1;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    object result = command.ExecuteScalar();

                    return result == null ? 0 : Convert.ToInt32(result);
                }
            }
        }

        // CREATE CHARGES IF THEY DO NOT EXIST
        private void EnsureAssessmentCharges(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId)
        {
            string checkSql = @"
                SELECT COUNT(*)
                FROM AssessmentCharges
                WHERE AssessmentId = @AssessmentId;";

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = checkSql;
                command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    return;
            }

            string assessmentSql = @"
                SELECT
                    a.TotalFees,
                    a.Discount,
                    sec.GradeLevel
                FROM Assessments a
                INNER JOIN Enrollments e
                    ON a.EnrollmentId = e.EnrollmentId
                INNER JOIN Sections sec
                    ON e.SectionId = sec.SectionId
                WHERE a.AssessmentId = @AssessmentId;";

            decimal totalFees;
            decimal discount;
            string gradeLevel;

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = assessmentSql;
                command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new Exception("Assessment not found.");

                    totalFees = Convert.ToDecimal(reader["TotalFees"]);
                    discount = Convert.ToDecimal(reader["Discount"]);
                    gradeLevel = reader["GradeLevel"].ToString();
                }
            }

            decimal tuition = 20000m;
            decimal mandatory = 3500m;

            if (gradeLevel != "Grade 1" &&
                gradeLevel != "Grade 2" &&
                gradeLevel != "Grade 3" &&
                gradeLevel != "Grade 4" &&
                gradeLevel != "Grade 5" &&
                gradeLevel != "Grade 6")
            {
                throw new Exception("Unsupported grade level.");
            }

            if (discount < 0 || discount > tuition ||
                Math.Abs(totalFees - (tuition + mandatory - discount)) > 0.01m)
            {
                throw new Exception(
                    "This older assessment does not match the current fee structure. " +
                    "Please review it before recording a payment."
                );
            }

            decimal discountPerQuarter = Math.Round(
                discount / 4m, 2, MidpointRounding.AwayFromZero);

            decimal q1Discount = discountPerQuarter;
            decimal q2Discount = discountPerQuarter;
            decimal q3Discount = discountPerQuarter;

            decimal q4Discount =
                discount - q1Discount - q2Discount - q3Discount;

            InsertCharge(connection, transaction, assessmentId,
                "Mandatory Fees", "Mandatory", 3500m);

            InsertCharge(connection, transaction, assessmentId,
                "Quarter 1", "Tuition", 5000m - q1Discount);

            InsertCharge(connection, transaction, assessmentId,
                "Quarter 2", "Tuition", 5000m - q2Discount);

            InsertCharge(connection, transaction, assessmentId,
                "Quarter 3", "Tuition", 5000m - q3Discount);

            InsertCharge(connection, transaction, assessmentId,
                "Quarter 4", "Tuition", 5000m - q4Discount);
        }

        // INSERT CHARGE
        private void InsertCharge(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId,
            string chargeName,
            string chargeType,
            decimal finalAmount)
        {
            string sql = @"
                INSERT INTO AssessmentCharges
                (
                    AssessmentId,
                    ChargeName,
                    ChargeType,
                    OriginalAmount,
                    DiscountAmount,
                    FinalAmount
                )
                VALUES
                (
                    @AssessmentId,
                    @ChargeName,
                    @ChargeType,
                    @OriginalAmount,
                    @DiscountAmount,
                    @FinalAmount
                );";

            decimal originalAmount =
                chargeType == "Mandatory" ? 3500m : 5000m;

            decimal discountAmount = originalAmount - finalAmount;

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;

                command.Parameters.AddWithValue("@AssessmentId", assessmentId);
                command.Parameters.AddWithValue("@ChargeName", chargeName);
                command.Parameters.AddWithValue("@ChargeType", chargeType);
                command.Parameters.AddWithValue("@OriginalAmount", originalAmount);
                command.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                command.Parameters.AddWithValue("@FinalAmount", finalAmount);

                command.ExecuteNonQuery();
            }
        }

        // GET TOTAL PAYMENTS FOR AN ASSESSMENT
        private decimal GetTotalPaid(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId)
        {
            string sql = @"
                SELECT COALESCE(SUM(Amount), 0)
                FROM Payments
                WHERE AssessmentId = @AssessmentId;";

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        // ALLOCATE ONE PAYMENT TO CHARGES IN ORDER
        private void AllocatePayment(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int paymentId,
            int assessmentId,
            decimal paymentAmount)
        {
            string chargesSql = @"
                SELECT
                    c.ChargeId,
                    c.FinalAmount,
                    COALESCE(SUM(pa.Amount), 0) AS AllocatedAmount
                FROM AssessmentCharges c
                LEFT JOIN PaymentAllocations pa
                    ON c.ChargeId = pa.ChargeId
                WHERE c.AssessmentId = @AssessmentId
                GROUP BY c.ChargeId, c.FinalAmount
                ORDER BY
                    CASE c.ChargeName
                        WHEN 'Mandatory Fees' THEN 0
                        WHEN 'Quarter 1' THEN 1
                        WHEN 'Quarter 2' THEN 2
                        WHEN 'Quarter 3' THEN 3
                        WHEN 'Quarter 4' THEN 4
                        ELSE 5
                    END;";

            var charges = new List<(int id, decimal remaining)>();

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = chargesSql;
                command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int chargeId = reader.GetInt32(0);
                        decimal finalAmount = Convert.ToDecimal(reader.GetValue(1));
                        decimal allocated = Convert.ToDecimal(reader.GetValue(2));

                        decimal remaining = finalAmount - allocated;

                        if (remaining > 0)
                            charges.Add((chargeId, remaining));
                    }
                }
            }

            decimal amountLeft = paymentAmount;

            foreach (var charge in charges)
            {
                if (amountLeft <= 0)
                    break;

                decimal allocation = Math.Min(amountLeft, charge.remaining);

                string insertSql = @"
                    INSERT INTO PaymentAllocations
                    (PaymentId, ChargeId, Amount)
                    VALUES
                    (@PaymentId, @ChargeId, @Amount);";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertSql;

                    command.Parameters.AddWithValue("@PaymentId", paymentId);
                    command.Parameters.AddWithValue("@ChargeId", charge.id);
                    command.Parameters.AddWithValue("@Amount", allocation);

                    command.ExecuteNonQuery();
                }

                amountLeft -= allocation;
            }

            if (amountLeft > 0.01m)
            {
                throw new Exception(
                    "Payment exceeds the remaining assessment charges."
                );
            }
        }

        // ALLOCATE OLD PAYMENTS THAT HAVE NOT BEEN ALLOCATED YET
        private void AllocatePreviousPayments(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId)
        {
            string sql = @"
                SELECT p.PaymentId, p.Amount
                FROM Payments p
                WHERE p.AssessmentId = @AssessmentId
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM PaymentAllocations pa
                      WHERE pa.PaymentId = p.PaymentId
                  )
                ORDER BY p.PaymentId;";

            var previousPayments = new List<(int id, decimal amount)>();

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        previousPayments.Add((
                            reader.GetInt32(0),
                            Convert.ToDecimal(reader.GetValue(1))
                        ));
                    }
                }
            }

            foreach (var payment in previousPayments)
            {
                AllocatePayment(
                    connection,
                    transaction,
                    payment.id,
                    assessmentId,
                    payment.amount
                );
            }
        }

        // GET PAYMENT ALLOCATION PREVIEW
        public List<PaymentAllocationPreview> GetPaymentAllocationPreview(
            int assessmentId,
            decimal paymentAmount)
        {
            var result = new List<PaymentAllocationPreview>();

            if (assessmentId <= 0 || paymentAmount <= 0)
                return result;

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                var charges = new List<ChargeBalance>();

                string chargesSql = @"
                    SELECT
                        c.ChargeId,
                        c.ChargeName,
                        c.FinalAmount,
                        COALESCE(SUM(pa.Amount), 0) AS AllocatedAmount
                    FROM AssessmentCharges c
                    LEFT JOIN PaymentAllocations pa
                        ON c.ChargeId = pa.ChargeId
                    WHERE c.AssessmentId = @AssessmentId
                    GROUP BY c.ChargeId, c.ChargeName, c.FinalAmount
                    ORDER BY
                        CASE c.ChargeName
                            WHEN 'Mandatory Fees' THEN 0
                            WHEN 'Quarter 1' THEN 1
                            WHEN 'Quarter 2' THEN 2
                            WHEN 'Quarter 3' THEN 3
                            WHEN 'Quarter 4' THEN 4
                            ELSE 5
                        END;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = chargesSql;
                    command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal finalAmount =
                                Convert.ToDecimal(reader["FinalAmount"]);

                            decimal allocatedAmount =
                                Convert.ToDecimal(reader["AllocatedAmount"]);

                            charges.Add(new ChargeBalance
                            {
                                ChargeId = Convert.ToInt32(reader["ChargeId"]),
                                ChargeName = Convert.ToString(reader["ChargeName"]),
                                Remaining = Math.Max(
                                    0, finalAmount - allocatedAmount)
                            });
                        }
                    }
                }

                // SIMULATE PREVIOUS PAYMENTS WITHOUT SAVING
                string previousPaymentsSql = @"
                    SELECT p.Amount
                    FROM Payments p
                    WHERE p.AssessmentId = @AssessmentId
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM PaymentAllocations pa
                          WHERE pa.PaymentId = p.PaymentId
                      )
                    ORDER BY p.PaymentId;";

                var previousPayments = new List<decimal>();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = previousPaymentsSql;
                    command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            previousPayments.Add(
                                Convert.ToDecimal(reader["Amount"]));
                        }
                    }
                }

                foreach (decimal previousAmount in previousPayments)
                {
                    decimal amountLeft = previousAmount;

                    foreach (var charge in charges)
                    {
                        if (amountLeft <= 0)
                            break;

                        decimal applied = Math.Min(
                            amountLeft, charge.Remaining);

                        charge.Remaining -= applied;
                        amountLeft -= applied;
                    }
                }

                // CALCULATE CURRENT PAYMENT
                decimal currentAmountLeft = paymentAmount;

                foreach (var charge in charges)
                {
                    decimal applied = Math.Min(
                        currentAmountLeft, charge.Remaining);

                    result.Add(new PaymentAllocationPreview
                    {
                        ChargeName = charge.ChargeName,
                        AppliedAmount = applied
                    });

                    charge.Remaining -= applied;
                    currentAmountLeft -= applied;
                }
            }

            return result;
        }

        // TEMPORARY CHARGE BALANCE FOR PREVIEW
        private class ChargeBalance
        {
            public int ChargeId { get; set; }
            public string ChargeName { get; set; }
            public decimal Remaining { get; set; }
        }

        // RECORD PAYMENT AND ALLOCATE IT
        public int RecordPayment(
            int assessmentId,
            decimal amount,
            string paymentMethod,
            string referenceNumber)
        {
            if (amount <= 0)
                throw new Exception("Payment amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(paymentMethod))
                throw new Exception("Please select a payment method.");

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        decimal totalFees;

                        string assessmentSql = @"
                            SELECT TotalFees
                            FROM Assessments
                            WHERE AssessmentId = @AssessmentId;";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = assessmentSql;
                            command.Parameters.AddWithValue("@AssessmentId", assessmentId);

                            object queryResult = command.ExecuteScalar();

                            if (queryResult == null)
                                throw new Exception("Assessment not found.");

                            totalFees = Convert.ToDecimal(queryResult);
                        }

                        EnsureAssessmentCharges(
                            connection, transaction, assessmentId);

                        AllocatePreviousPayments(
                            connection, transaction, assessmentId);

                        decimal totalPaid = GetTotalPaid(
                            connection, transaction, assessmentId);

                        decimal balance = totalFees - totalPaid;

                        if (balance <= 0)
                            throw new Exception("This assessment is already fully paid.");

                        if (amount > balance)
                            throw new Exception(
                                "Payment cannot exceed the remaining balance of ₱" +
                                balance.ToString("N2") + "."
                            );

                        if (amount < 1000m && amount != balance)
                            throw new Exception(
                                "Minimum payment is ₱1,000.00. " +
                                "You may pay a smaller amount only when settling the exact remaining balance."
                            );

                        string paymentSql = @"
                            INSERT INTO Payments
                            (
                                AssessmentId,
                                Amount,
                                PaymentMethod,
                                ReferenceNumber
                            )
                            VALUES
                            (
                                @AssessmentId,
                                @Amount,
                                @PaymentMethod,
                                @ReferenceNumber
                            );

                            SELECT last_insert_rowid();";

                        int paymentId;

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = paymentSql;

                            command.Parameters.AddWithValue(
                                "@AssessmentId", assessmentId);

                            command.Parameters.AddWithValue(
                                "@Amount", amount);

                            command.Parameters.AddWithValue(
                                "@PaymentMethod", paymentMethod);

                            command.Parameters.AddWithValue(
                                "@ReferenceNumber",
                                string.IsNullOrWhiteSpace(referenceNumber)
                                    ? (object)DBNull.Value
                                    : referenceNumber
                            );

                            paymentId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        AllocatePayment(
                            connection,
                            transaction,
                            paymentId,
                            assessmentId,
                            amount
                        );

                        transaction.Commit();

                        return paymentId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // GET PAYMENT RECEIPT INCLUDING ACTUAL PAYMENT ALLOCATIONS
        public PaymentReceipt GetPaymentReceipt(int paymentId)
        {
            PaymentReceipt receipt = null;

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT
                        p.PaymentId,
                        p.PaymentDate,
                        p.Amount,
                        p.PaymentMethod,
                        p.ReferenceNumber,
                        s.StudentId,
                        s.LRN,
                        s.LastName || ', ' || s.FirstName AS StudentName,
                        a.TotalFees,

                        (
                            COALESCE(a.TotalFees, 0)
                            - COALESCE((
                                SELECT SUM(previous.Amount)
                                FROM Payments previous
                                WHERE previous.AssessmentId = p.AssessmentId
                                  AND previous.PaymentId < p.PaymentId
                            ), 0)
                        ) AS PreviousBalance,

                        (
                            COALESCE(a.TotalFees, 0)
                            - COALESCE((
                                SELECT SUM(allPayments.Amount)
                                FROM Payments allPayments
                                WHERE allPayments.AssessmentId = p.AssessmentId
                                  AND allPayments.PaymentId <= p.PaymentId
                            ), 0)
                        ) AS RemainingBalance

                    FROM Payments p
                    INNER JOIN Assessments a
                        ON p.AssessmentId = a.AssessmentId
                    INNER JOIN Enrollments e
                        ON a.EnrollmentId = e.EnrollmentId
                    INNER JOIN Students s
                        ON e.StudentId = s.StudentId
                    WHERE p.PaymentId = @PaymentId;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@PaymentId", paymentId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        receipt = new PaymentReceipt
                        {
                            PaymentId = Convert.ToInt32(reader["PaymentId"]),
                            PaymentDate = Convert.ToString(reader["PaymentDate"]),
                            Amount = Convert.ToDecimal(reader["Amount"]),
                            PaymentMethod = Convert.ToString(reader["PaymentMethod"]),

                            ReferenceNumber = reader.IsDBNull(4)
                                ? ""
                                : reader.GetString(4),

                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            LRN = Convert.ToString(reader["LRN"]),
                            StudentName = Convert.ToString(reader["StudentName"]),
                            TotalAssessment = Convert.ToDecimal(reader["TotalFees"]),
                            PreviousBalance = Convert.ToDecimal(reader["PreviousBalance"]),
                            RemainingBalance = Convert.ToDecimal(reader["RemainingBalance"])
                        };
                    }
                }

                // GET ONLY THE AMOUNTS ALLOCATED TO THIS SPECIFIC PAYMENT
                string allocationSql = @"
                    SELECT
                        c.ChargeName,
                        SUM(pa.Amount) AS AppliedAmount
                    FROM PaymentAllocations pa
                    INNER JOIN AssessmentCharges c
                        ON pa.ChargeId = c.ChargeId
                    WHERE pa.PaymentId = @PaymentId
                    GROUP BY c.ChargeId, c.ChargeName
                    HAVING SUM(pa.Amount) > 0
                    ORDER BY
                        CASE c.ChargeName
                            WHEN 'Mandatory Fees' THEN 0
                            WHEN 'Quarter 1' THEN 1
                            WHEN 'Quarter 2' THEN 2
                            WHEN 'Quarter 3' THEN 3
                            WHEN 'Quarter 4' THEN 4
                            ELSE 5
                        END;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = allocationSql;
                    command.Parameters.AddWithValue("@PaymentId", paymentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            receipt.Allocations.Add(
                                new PaymentReceiptAllocation
                                {
                                    ChargeName = Convert.ToString(reader["ChargeName"]),
                                    AppliedAmount = Convert.ToDecimal(reader["AppliedAmount"])
                                });
                        }
                    }
                }
            }

            return receipt;
        }

        // GET PAYMENT HISTORY
        public List<dynamic> GetPaymentHistory(string searchText = "")
        {
            var payments = new List<dynamic>();

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT
                        p.PaymentId,
                        s.StudentId,
                        s.LRN,
                        s.LastName || ', ' || s.FirstName AS StudentName,
                        p.Amount,
                        p.PaymentMethod,
                        p.ReferenceNumber,
                        p.PaymentDate
                    FROM Payments p

                    INNER JOIN Assessments a
                        ON p.AssessmentId = a.AssessmentId

                    INNER JOIN Enrollments e
                        ON a.EnrollmentId = e.EnrollmentId

                    INNER JOIN Students s
                        ON e.StudentId = s.StudentId

                    WHERE
                        @SearchText = ''
                        OR CAST(p.PaymentId AS TEXT) = @SearchText
                        OR CAST(s.StudentId AS TEXT) = @SearchText
                        OR s.LRN LIKE '%' || @SearchText || '%'
                        OR s.LastName LIKE '%' || @SearchText || '%'
                        OR s.FirstName LIKE '%' || @SearchText || '%'
                        OR (s.LastName || ', ' || s.FirstName)
                            LIKE '%' || @SearchText || '%'

                    ORDER BY p.PaymentDate DESC;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@SearchText", searchText ?? "");

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            payments.Add(new
                            {
                                PaymentId = reader.GetInt32(0),
                                StudentId = reader.GetInt32(1),
                                LRN = reader.GetString(2),
                                StudentName = reader.GetString(3),
                                Amount = reader.GetDouble(4),
                                PaymentMethod = reader.GetString(5),

                                ReferenceNumber = reader.IsDBNull(6)
                                    ? ""
                                    : reader.GetString(6),

                                PaymentDate = reader.GetString(7)
                            });
                        }
                    }
                }
            }

            return payments;
        }

        // GET COLLECTIONS TODAY
        public decimal GetCollectionsToday()
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COALESCE(SUM(Amount), 0)
                    FROM Payments
                    WHERE date(PaymentDate, 'localtime') =
                          date('now', 'localtime');";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    return Convert.ToDecimal(command.ExecuteScalar());
                }
            }
        }

        // GET CHARGE PAYMENT STATUSES
        public Dictionary<string, string> GetChargePaymentStatuses(int assessmentId)
        {
            var statuses = new Dictionary<string, string>();

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        c.ChargeName,
                        c.FinalAmount,
                        COALESCE(SUM(pa.Amount), 0) AS TotalPaid
                    FROM AssessmentCharges c
                    LEFT JOIN PaymentAllocations pa
                        ON c.ChargeId = pa.ChargeId
                    WHERE c.AssessmentId = @AssessmentId
                    GROUP BY c.ChargeId, c.ChargeName, c.FinalAmount;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    command.Parameters.AddWithValue(
                        "@AssessmentId", assessmentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string chargeName =
                                reader["ChargeName"].ToString();

                            decimal required =
                                Convert.ToDecimal(reader["FinalAmount"]);

                            decimal paid =
                                Convert.ToDecimal(reader["TotalPaid"]);

                            string status = "UNPAID";

                            if (required > 0 && paid >= required)
                                status = "PAID";
                            else if (paid > 0)
                                status = "PARTIALLY PAID";

                            statuses[chargeName] = status;
                        }
                    }
                }
            }

            return statuses;
        }
        // GET REMAINING BALANCE OF EACH CHARGE
        public Dictionary<string, decimal> GetChargeRemainingBalances(
            int assessmentId)
        {
            var balances = new Dictionary<string, decimal>();

            if (assessmentId <= 0)
                return balances;

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // CREATE CHARGES IF THEY DO NOT EXIST
                        EnsureAssessmentCharges(
                            connection,
                            transaction,
                            assessmentId
                        );

                        // ALLOCATE OLD PAYMENTS THAT HAVE NO ALLOCATION RECORDS
                        AllocatePreviousPayments(
                            connection,
                            transaction,
                            assessmentId
                        );

                        string sql = @"
                    SELECT
                        c.ChargeName,
                        c.FinalAmount,
                        COALESCE(SUM(pa.Amount), 0) AS TotalPaid
                    FROM AssessmentCharges c
                    LEFT JOIN PaymentAllocations pa
                        ON c.ChargeId = pa.ChargeId
                    WHERE c.AssessmentId = @AssessmentId
                    GROUP BY
                        c.ChargeId,
                        c.ChargeName,
                        c.FinalAmount
                    ORDER BY
                        CASE c.ChargeName
                            WHEN 'Mandatory Fees' THEN 0
                            WHEN 'Quarter 1' THEN 1
                            WHEN 'Quarter 2' THEN 2
                            WHEN 'Quarter 3' THEN 3
                            WHEN 'Quarter 4' THEN 4
                            ELSE 5
                        END;";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = sql;
                            command.Parameters.AddWithValue(
                                "@AssessmentId",
                                assessmentId
                            );

                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string chargeName =
                                        Convert.ToString(reader["ChargeName"]);

                                    decimal finalAmount =
                                        Convert.ToDecimal(reader["FinalAmount"]);

                                    decimal totalPaid =
                                        Convert.ToDecimal(reader["TotalPaid"]);

                                    decimal remaining =
                                        Math.Max(0m, finalAmount - totalPaid);

                                    balances[chargeName] = remaining;
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return balances;
        }
        public class StatementOfAccountLine
        {
            public string ChargeName { get; set; }
            public decimal RequiredAmount { get; set; }
            public decimal AmountPaid { get; set; }
            public decimal Balance { get; set; }
            public string Status { get; set; }
        }
        // GET STATEMENT OF ACCOUNT
        public List<StatementOfAccountLine> GetStatementOfAccount(
            int assessmentId)
        {
            var result = new List<StatementOfAccountLine>();

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // CREATE CHARGES IF THEY DO NOT EXIST
                        EnsureAssessmentCharges(
                            connection,
                            transaction,
                            assessmentId
                        );

                        // ALLOCATE OLD PAYMENTS IF NEEDED
                        AllocatePreviousPayments(
                            connection,
                            transaction,
                            assessmentId
                        );

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                string sql = @"
            SELECT
                c.ChargeName,
                c.FinalAmount,
                COALESCE(SUM(pa.Amount), 0) AS AmountPaid
            FROM AssessmentCharges c
            LEFT JOIN PaymentAllocations pa
                ON c.ChargeId = pa.ChargeId
            WHERE c.AssessmentId = @AssessmentId
            GROUP BY
                c.ChargeId,
                c.ChargeName,
                c.FinalAmount
            ORDER BY
                CASE c.ChargeName
                    WHEN 'Mandatory Fees' THEN 0
                    WHEN 'Quarter 1' THEN 1
                    WHEN 'Quarter 2' THEN 2
                    WHEN 'Quarter 3' THEN 3
                    WHEN 'Quarter 4' THEN 4
                    ELSE 5
                END;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue(
                        "@AssessmentId", assessmentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal required =
                                Convert.ToDecimal(reader["FinalAmount"]);

                            decimal paid =
                                Convert.ToDecimal(reader["AmountPaid"]);

                            decimal balance =
                                Math.Max(0, required - paid);

                            string status = "UNPAID";

                            if (balance <= 0)
                                status = "PAID";
                            else if (paid > 0)
                                status = "PARTIALLY PAID";

                            result.Add(new StatementOfAccountLine
                            {
                                ChargeName =
                                    Convert.ToString(reader["ChargeName"]),

                                RequiredAmount = required,
                                AmountPaid = paid,
                                Balance = balance,
                                Status = status
                            });
                        }
                    }
                }
            }

            return result;
        }
    }
}
