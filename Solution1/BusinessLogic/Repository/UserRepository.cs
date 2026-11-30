
using System;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Model;

namespace BusinessLogic.Repository
{
    public class UserRepository
    {
        private readonly SQLiteDatabase _database;

        public UserRepository()
        {
            _database = new SQLiteDatabase();
            _database.InitializeDatabase();
        }

        // LOGIN
        public User Login(string username, string password)
        {
            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT UserId, Username, Role
                    FROM Users
                    WHERE Username = @Username
                    AND Password = @Password";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Username = reader["Username"].ToString() ?? "",
                                Role = reader["Role"].ToString() ?? ""
                            };
                        }
                    }
                }

                return null;
            }
        }

        // REGISTER RECOVERY CODE
        public bool SetRecoveryCode(string username, string recoveryCode)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(recoveryCode))
            {
                return false;
            }

            byte[] salt = new byte[16];

            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = HashRecoveryCode(recoveryCode, salt);

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    UPDATE Users
                    SET RecoveryCodeHash = @Hash,
                        RecoveryCodeSalt = @Salt
                    WHERE Username = @Username";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@Hash", Convert.ToBase64String(hash));

                    command.Parameters.AddWithValue(
                        "@Salt", Convert.ToBase64String(salt));

                    command.Parameters.AddWithValue(
                        "@Username", username);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // VERIFY RECOVERY CODE
        public bool VerifyRecoveryCode(string username, string recoveryCode)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(recoveryCode))
            {
                return false;
            }

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT RecoveryCodeHash, RecoveryCodeSalt
                    FROM Users
                    WHERE Username = @Username";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        if (reader["RecoveryCodeHash"] == DBNull.Value ||
                            reader["RecoveryCodeSalt"] == DBNull.Value)
                        {
                            return false;
                        }

                        byte[] storedHash = Convert.FromBase64String(
                            reader["RecoveryCodeHash"].ToString());

                        byte[] salt = Convert.FromBase64String(
                            reader["RecoveryCodeSalt"].ToString());

                        byte[] enteredHash =
                            HashRecoveryCode(recoveryCode, salt);

                        return SecureCompare(storedHash, enteredHash);
                    }
                }
            }
        }

        // RESET PASSWORD
        public bool ResetPassword(
            string username,
            string recoveryCode,
            string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(recoveryCode) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            using (var connection = _database.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    // Verify recovery code again before resetting
                    string verifySql = @"
                        SELECT RecoveryCodeHash, RecoveryCodeSalt
                        FROM Users
                        WHERE Username = @Username";

                    string storedHashText = null;
                    string storedSaltText = null;

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = verifySql;
                        command.Parameters.AddWithValue(
                            "@Username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["RecoveryCodeHash"] != DBNull.Value &&
                                    reader["RecoveryCodeSalt"] != DBNull.Value)
                                {
                                    storedHashText =
                                        reader["RecoveryCodeHash"].ToString();

                                    storedSaltText =
                                        reader["RecoveryCodeSalt"].ToString();
                                }
                            }
                        }
                    }

                    if (storedHashText == null || storedSaltText == null)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    byte[] storedHash =
                        Convert.FromBase64String(storedHashText);

                    byte[] salt =
                        Convert.FromBase64String(storedSaltText);

                    byte[] enteredHash =
                        HashRecoveryCode(recoveryCode, salt);

                    if (!SecureCompare(storedHash, enteredHash))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // Update password
                    string updateSql = @"
                        UPDATE Users
                        SET Password = @Password
                        WHERE Username = @Username";

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = updateSql;

                        command.Parameters.AddWithValue(
                            "@Password", newPassword);

                        command.Parameters.AddWithValue(
                            "@Username", username);

                        int result = command.ExecuteNonQuery();

                        if (result <= 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    transaction.Commit();
                    return true;
                }
            }
        }

        // HASH RECOVERY CODE
        private byte[] HashRecoveryCode(
            string recoveryCode,
            byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                recoveryCode,
                salt,
                100000,
                HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }

        // SECURE COMPARISON (COMPATIBLE WITH .NET FRAMEWORK 4.7.2)
        private bool SecureCompare(byte[] first, byte[] second)
        {
            if (first == null || second == null)
                return false;

            if (first.Length != second.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < first.Length; i++)
            {
                difference |= first[i] ^ second[i];
            }

            return difference == 0;
        }
    }
}
