
using System;
using System.Collections.Generic;
using Model;
using Microsoft.Data.Sqlite;

namespace BusinessLogic.Repository
{
    public class AssessmentRepository
    {
        private readonly SQLiteDatabase _database;

        public AssessmentRepository()
        {
            _database = new SQLiteDatabase();
            _database.InitializeDatabase();
            EnsureEnrollmentStatusColumn();
        }

        // Add Status to existing databases without deleting enrollment history.
        private void EnsureEnrollmentStatusColumn()
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();
                bool hasStatusColumn = false;

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA table_info(Enrollments);";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (string.Equals(reader["name"].ToString(), "Status", StringComparison.OrdinalIgnoreCase))
                            {
                                hasStatusColumn = true;
                                break;
                            }
                        }
                    }
                }

                if (!hasStatusColumn)
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "ALTER TABLE Enrollments ADD COLUMN Status TEXT NOT NULL DEFAULT 'ENROLLED';";
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        // GET TUITION FEE
        public decimal GetTuitionFee(string gradeLevel)
        {
            switch (gradeLevel)
            {
                case "Grade 1":
                case "Grade 2":
                case "Grade 3":
                case "Grade 4":
                case "Grade 5":
                case "Grade 6":
                    return 20000;
                default:
                    return 0;
            }
        }

        // GET MANDATORY SCHOOL FEES
        public decimal GetMandatorySchoolFees(string gradeLevel)
        {
            switch (gradeLevel)
            {
                case "Grade 1":
                case "Grade 2":
                case "Grade 3":
                case "Grade 4":
                case "Grade 5":
                case "Grade 6":
                    return 3500;
                default:
                    return 0;
            }
        }

        // CALCULATE DISCOUNT
        public decimal CalculateDiscount(
            decimal tuitionFee,
            decimal discountPercent)
        {
            return tuitionFee * (discountPercent / 100);
        }

        // CALCULATE TOTAL ASSESSMENT
        public decimal CalculateTotalAssessment(
            decimal tuitionFee,
            decimal mandatorySchoolFees,
            decimal discountAmount)
        {
            return tuitionFee + mandatorySchoolFees - discountAmount;
        }

        // CHECK IF STUDENT HAS ANY ENROLLMENT
        public bool HasAnyEnrollment(int studentId)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Enrollments
                    WHERE StudentId = @StudentId;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@StudentId", studentId);

                    int count = Convert.ToInt32(
                        command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        // CREATE THE FIVE CHARGES FOR AN ASSESSMENT
        private void CreateAssessmentCharges(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId,
            string gradeLevel,
            decimal totalFees,
            decimal discount)
        {
            decimal tuition = GetTuitionFee(gradeLevel);
            decimal mandatoryFees = GetMandatorySchoolFees(gradeLevel);

            if (tuition <= 0 || mandatoryFees <= 0)
            {
                throw new Exception(
                    "Invalid grade level for assessment charges.");
            }

            if (discount < 0 || discount > tuition)
            {
                throw new Exception(
                    "Invalid scholarship discount amount.");
            }

            decimal expectedTotal =
                tuition + mandatoryFees - discount;

            if (Math.Abs(expectedTotal - totalFees) > 0.01m)
            {
                throw new Exception(
                    "Assessment total does not match the tuition, mandatory fees, and discount.");
            }

            decimal discountPerQuarter = Math.Round(
                discount / 4m,
                2,
                MidpointRounding.AwayFromZero);

            decimal quarter1Discount = discountPerQuarter;
            decimal quarter2Discount = discountPerQuarter;
            decimal quarter3Discount = discountPerQuarter;

            decimal quarter4Discount =
                discount -
                quarter1Discount -
                quarter2Discount -
                quarter3Discount;

            // MANDATORY FEES
            InsertCharge(
                connection, transaction, assessmentId,
                "Mandatory Fees", "Mandatory",
                mandatoryFees, 0, mandatoryFees);

            // QUARTER 1
            InsertCharge(
                connection, transaction, assessmentId,
                "Quarter 1", "Tuition",
                5000, quarter1Discount,
                5000 - quarter1Discount);

            // QUARTER 2
            InsertCharge(
                connection, transaction, assessmentId,
                "Quarter 2", "Tuition",
                5000, quarter2Discount,
                5000 - quarter2Discount);

            // QUARTER 3
            InsertCharge(
                connection, transaction, assessmentId,
                "Quarter 3", "Tuition",
                5000, quarter3Discount,
                5000 - quarter3Discount);

            // QUARTER 4
            InsertCharge(
                connection, transaction, assessmentId,
                "Quarter 4", "Tuition",
                5000, quarter4Discount,
                5000 - quarter4Discount);
        }

        // INSERT ONE ASSESSMENT CHARGE
        private void InsertCharge(
            SqliteConnection connection,
            SqliteTransaction transaction,
            int assessmentId,
            string chargeName,
            string chargeType,
            decimal originalAmount,
            decimal discountAmount,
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

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;

                command.Parameters.AddWithValue(
                    "@AssessmentId", assessmentId);

                command.Parameters.AddWithValue(
                    "@ChargeName", chargeName);

                command.Parameters.AddWithValue(
                    "@ChargeType", chargeType);

                command.Parameters.AddWithValue(
                    "@OriginalAmount", originalAmount);

                command.Parameters.AddWithValue(
                    "@DiscountAmount", discountAmount);

                command.Parameters.AddWithValue(
                    "@FinalAmount", finalAmount);

                command.ExecuteNonQuery();
            }
        }

        // SAVE ASSESSMENT FOR EXISTING ENROLLMENT
        public void SaveAssessment(
            int studentId,
            string schoolYear,
            decimal totalFees,
            decimal discount)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int enrollmentId;
                        string gradeLevel;

                        string enrollmentSql = @"
                            SELECT
                                e.EnrollmentId,
                                sec.GradeLevel
                            FROM Enrollments e
                            INNER JOIN Sections sec
                                ON e.SectionId = sec.SectionId
                            WHERE e.StudentId = @StudentId
                              AND e.SchoolYear = @SchoolYear
                            LIMIT 1;";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = enrollmentSql;

                            command.Parameters.AddWithValue(
                                "@StudentId", studentId);

                            command.Parameters.AddWithValue(
                                "@SchoolYear", schoolYear);

                            using (var reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new Exception(
                                        "The student has no enrollment for this school year.");
                                }

                                enrollmentId = reader.GetInt32(0);
                                gradeLevel = reader.GetString(1);
                            }
                        }

                        string assessmentSql = @"
                            INSERT INTO Assessments
                                (EnrollmentId, TotalFees, Discount)
                            VALUES
                                (@EnrollmentId, @TotalFees, @Discount);

                            SELECT last_insert_rowid();";

                        int assessmentId;

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = assessmentSql;

                            command.Parameters.AddWithValue(
                                "@EnrollmentId", enrollmentId);

                            command.Parameters.AddWithValue(
                                "@TotalFees", totalFees);

                            command.Parameters.AddWithValue(
                                "@Discount", discount);

                            assessmentId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        CreateAssessmentCharges(
                            connection,
                            transaction,
                            assessmentId,
                            gradeLevel,
                            totalFees,
                            discount);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // CREATE ENROLLMENT AND ASSESSMENT
        public void CreateEnrollmentAndAssessment(
            int studentId,
            int sectionId,
            string schoolYear,
            decimal totalFees,
            decimal discount)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int enrollmentId;

                        string enrollmentSql = @"
                            INSERT INTO Enrollments
                                (StudentId, SectionId, SchoolYear)
                            VALUES
                                (@StudentId, @SectionId, @SchoolYear);

                            SELECT last_insert_rowid();";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = enrollmentSql;

                            command.Parameters.AddWithValue(
                                "@StudentId", studentId);

                            command.Parameters.AddWithValue(
                                "@SectionId", sectionId);

                            command.Parameters.AddWithValue(
                                "@SchoolYear", schoolYear);

                            enrollmentId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        string gradeSql = @"
                            SELECT GradeLevel
                            FROM Sections
                            WHERE SectionId = @SectionId;";

                        string gradeLevel;

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = gradeSql;

                            command.Parameters.AddWithValue(
                                "@SectionId", sectionId);

                            object result = command.ExecuteScalar();

                            if (result == null)
                            {
                                throw new Exception(
                                    "Selected section was not found.");
                            }

                            gradeLevel = result.ToString();
                        }

                        string assessmentSql = @"
                            INSERT INTO Assessments
                                (EnrollmentId, TotalFees, Discount)
                            VALUES
                                (@EnrollmentId, @TotalFees, @Discount);

                            SELECT last_insert_rowid();";

                        int assessmentId;

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = assessmentSql;

                            command.Parameters.AddWithValue(
                                "@EnrollmentId", enrollmentId);

                            command.Parameters.AddWithValue(
                                "@TotalFees", totalFees);

                            command.Parameters.AddWithValue(
                                "@Discount", discount);

                            assessmentId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        CreateAssessmentCharges(
                            connection,
                            transaction,
                            assessmentId,
                            gradeLevel,
                            totalFees,
                            discount);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // GET AVAILABLE SECTION ID
        public int GetAvailableSectionId(
            string gradeLevel,
            string schoolYear)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT SectionId
                    FROM Sections
                    WHERE GradeLevel = @GradeLevel
                      AND SchoolYear = @SchoolYear
                      AND IsActive = 1
                    ORDER BY SectionId
                    LIMIT 1;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@GradeLevel", gradeLevel);

                    command.Parameters.AddWithValue(
                        "@SchoolYear", schoolYear);

                    object result = command.ExecuteScalar();

                    return result == null
                        ? 0
                        : Convert.ToInt32(result);
                }
            }
        }

        // CHECK EXISTING ENROLLMENT
        public bool HasEnrollment(int studentId, string schoolYear)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Enrollments
                    WHERE StudentId = @StudentId
                      AND SchoolYear = @SchoolYear
                      AND UPPER(COALESCE(Status, 'ENROLLED')) <> 'DROP';";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@StudentId", studentId);

                    command.Parameters.AddWithValue(
                        "@SchoolYear", schoolYear);

                    long count = (long)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        // DROP THE ACTIVE ENROLLMENT. The old row and its assessment/payment history remain.
        public void DropEnrollment(int studentId, string schoolYear)
        {
            if (studentId <= 0)
                throw new ArgumentException("Please select a student.");
            if (string.IsNullOrWhiteSpace(schoolYear))
                throw new ArgumentException("School year is required to drop an enrollment.");

            using (var connection = _database.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
                            UPDATE Enrollments
                            SET Status = 'DROP'
                            WHERE EnrollmentId = (
                                SELECT EnrollmentId
                                FROM Enrollments
                                WHERE StudentId = @StudentId
                                  AND SchoolYear = @SchoolYear
                                  AND UPPER(COALESCE(Status, 'ENROLLED')) <> 'DROP'
                                ORDER BY EnrollmentId DESC
                                LIMIT 1
                            );";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = sql;
                            command.Parameters.AddWithValue("@StudentId", studentId);
                            command.Parameters.AddWithValue("@SchoolYear", schoolYear.Trim());

                            int affected = command.ExecuteNonQuery();
                            if (affected == 0)
                                throw new Exception("No active enrollment was found for this student and school year.");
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
        }

        // GET ASSESSED STUDENTS
        public List<dynamic> GetAssessedStudents()
        {
            var students = new List<dynamic>();

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT
                        s.StudentId,
                        s.LRN,
                        s.LastName,
                        s.FirstName,
                        s.MiddleName,
                        sec.GradeLevel,
                        sec.SectionName,
                        e.SchoolYear,
                        a.TotalFees,
                        a.Discount,
                        COALESCE(SUM(p.Amount), 0) AS TotalPaid,
                        a.TotalFees - COALESCE(SUM(p.Amount), 0) AS Balance
                    FROM Assessments a
                    INNER JOIN Enrollments e
                        ON a.EnrollmentId = e.EnrollmentId
                    INNER JOIN Students s
                        ON e.StudentId = s.StudentId
                    INNER JOIN Sections sec
                        ON e.SectionId = sec.SectionId
                    LEFT JOIN Payments p
                        ON a.AssessmentId = p.AssessmentId
                    WHERE UPPER(COALESCE(e.Status, 'ENROLLED')) <> 'DROP'
                    GROUP BY
                        a.AssessmentId,
                        s.StudentId,
                        s.LRN,
                        s.LastName,
                        s.FirstName,
                        s.MiddleName,
                        sec.GradeLevel,
                        sec.SectionName,
                        e.SchoolYear,
                        a.TotalFees,
                        a.Discount
                    ORDER BY s.LastName, s.FirstName;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double totalPaid = reader.GetDouble(10);
                            double balance = reader.GetDouble(11);

                            students.Add(new
                            {
                                StudentId = reader.GetInt32(0),
                                LRN = reader.GetString(1),
                                LastName = reader.GetString(2),
                                FirstName = reader.GetString(3),
                                MiddleName = reader.IsDBNull(4)
                                    ? ""
                                    : reader.GetString(4),
                                GradeLevel = reader.GetString(5),
                                Section = reader.GetString(6),
                                SchoolYear = reader.GetString(7),
                                TotalFees = reader.GetDouble(8),
                                Discount = reader.GetDouble(9),
                                TotalPaid = totalPaid,
                                Balance = balance,
                                PaymentStatus =
                                    balance <= 0 ? "Fully Paid" :
                                    totalPaid > 0 ? "Partially Paid" :
                                    "Unpaid"
                            });
                        }
                    }
                }
            }

            return students;
        }

        // GET LATEST ENROLLMENT STATUS OF A STUDENT
        public string GetLatestEnrollmentStatus(int studentId)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT Status
            FROM Enrollments
            WHERE StudentId = @StudentId
            ORDER BY EnrollmentId DESC
            LIMIT 1;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return "NOT ENROLLED";

                    return result.ToString().ToUpper();
                }
            }
        }
        // GET TOTAL ENROLLED STUDENTS
        // GET TOTAL ENROLLED STUDENTS
        public int GetTotalEnrolledStudents()
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT COUNT(DISTINCT StudentId)
            FROM Enrollments
            WHERE UPPER(COALESCE(Status, 'ENROLLED')) <> 'DROP';";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }

        // GET TOTAL ACTIVE SECTIONS
        public int GetTotalSections()
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Sections
                    WHERE IsActive = 1;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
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
                    WHERE DATE(PaymentDate) =
                          DATE('now', 'localtime');";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    return Convert.ToDecimal(
                        command.ExecuteScalar());
                }
            }
        }

        // GET OUTSTANDING BALANCE
        public decimal GetOutstandingBalance()
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COALESCE(SUM(
                        a.TotalFees - COALESCE(
                            (
                                SELECT SUM(p.Amount)
                                FROM Payments p
                                WHERE p.AssessmentId = a.AssessmentId
                            ),
                            0
                        )
                    ), 0)
                    FROM Assessments a;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    return Convert.ToDecimal(
                        command.ExecuteScalar());
                }
            }
        }

        // GET STUDENT ACCOUNT
        // GET STUDENT ACCOUNT
        public StudentAccount GetStudentAccount(int studentId)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                s.StudentId,

                CASE
                    WHEN e.EnrollmentId IS NULL
                        THEN 'Not Enrolled'

                    WHEN UPPER(COALESCE(e.Status, 'ENROLLED')) = 'DROP'
                        THEN 'DROP'

                    WHEN COALESCE(a.TotalFees, 0) -
                         COALESCE((
                             SELECT SUM(p.Amount)
                             FROM Payments p
                             WHERE p.AssessmentId = a.AssessmentId
                         ), 0) <= 0
                        THEN 'Fully Paid'

                    WHEN COALESCE((
                        SELECT SUM(p.Amount)
                        FROM Payments p
                        WHERE p.AssessmentId = a.AssessmentId
                    ), 0) > 0
                        THEN 'Partially Paid'

                    ELSE 'Unpaid'
                END AS EnrollmentStatus,

                COALESCE(a.TotalFees, 0) AS TotalAssessment,

                COALESCE((
                    SELECT SUM(p.Amount)
                    FROM Payments p
                    WHERE p.AssessmentId = a.AssessmentId
                ), 0) AS TotalPaid,

                CASE
                    WHEN UPPER(COALESCE(e.Status, 'ENROLLED')) = 'DROP'
                        THEN 0
                    ELSE COALESCE(
                        a.TotalFees - COALESCE((
                            SELECT SUM(p.Amount)
                            FROM Payments p
                            WHERE p.AssessmentId = a.AssessmentId
                        ), 0),
                        0
                    )
                END AS CurrentBalance

            FROM Students s

            LEFT JOIN Enrollments e
                ON e.EnrollmentId = (
                    SELECT EnrollmentId
                    FROM Enrollments
                    WHERE StudentId = s.StudentId
                    ORDER BY EnrollmentId DESC
                    LIMIT 1
                )

            LEFT JOIN Assessments a
                ON e.EnrollmentId = a.EnrollmentId

            WHERE s.StudentId = @StudentId;";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@StudentId", studentId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new StudentAccount
                            {
                                StudentId = Convert.ToInt32(
                                    reader["StudentId"]),

                                EnrollmentStatus =
                                    reader["EnrollmentStatus"].ToString(),

                                TotalAssessment = Convert.ToDecimal(
                                    reader["TotalAssessment"]),

                                TotalPaid = Convert.ToDecimal(
                                    reader["TotalPaid"]),

                                CurrentBalance = Convert.ToDecimal(
                                    reader["CurrentBalance"])
                            };
                        }
                    }
                }
            }

            return null;
        }


        public bool DropLatestEnrollment(int studentId)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
            UPDATE Enrollments
            SET Status = 'DROP'
            WHERE EnrollmentId = (
                SELECT EnrollmentId
                FROM Enrollments
                WHERE StudentId = @StudentId
                  AND UPPER(COALESCE(Status, 'ENROLLED')) <> 'DROP'
                ORDER BY EnrollmentId DESC
                LIMIT 1
            );";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@StudentId", studentId);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

    }
}
