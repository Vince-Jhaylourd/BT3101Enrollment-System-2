
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BusinessLogic
{
    public class SQLiteDatabase
    {
        private readonly string _connectionString;

        public SQLiteDatabase()
        {
            string databasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "EnrollmentDatabase.db"
            );

            _connectionString =
                $"Data Source={databasePath};Foreign Keys=True";
        }

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        public void InitializeDatabase()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string createTablesSql = @"

                PRAGMA foreign_keys = ON;

                -- USERS TABLE
                CREATE TABLE IF NOT EXISTS Users
                (
                    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );

                INSERT OR IGNORE INTO Users
                    (Username, Password, Role)
                VALUES
                    ('admin', '12345', 'Admin'),
                    ('registrar', '12345', 'Registrar'),
                    ('cashier', '12345', 'Cashier');


                -- STUDENTS TABLE
                CREATE TABLE IF NOT EXISTS Students
                (
                    StudentId INTEGER PRIMARY KEY AUTOINCREMENT,

                    LRN TEXT NOT NULL
                        CHECK (
                            length(LRN) = 12
                            AND LRN NOT GLOB '*[^0-9]*'
                        ),

                    LastName TEXT NOT NULL,
                    FirstName TEXT NOT NULL,
                    MiddleName TEXT NULL,

                    Gender TEXT NOT NULL
                        CHECK (Gender IN ('Male', 'Female')),

                    DateOfBirth TEXT NOT NULL,
                    ContactNo TEXT NOT NULL,
                    GuardianName TEXT NOT NULL,
                    Relationship TEXT NOT NULL,
                    GuardianContact TEXT NOT NULL,
                    Address TEXT NULL,

                    -- STUDENT TYPE INFORMATION
                    StudentType TEXT NOT NULL DEFAULT 'New Student',
                    PreviousSchool TEXT NULL,
                    PreviousSchoolYear TEXT NULL,

                    -- DOCUMENT REQUIREMENTS
                    HasBirthCertificate INTEGER NOT NULL DEFAULT 0,
                    HasGoodMoral INTEGER NOT NULL DEFAULT 0,
                    HasForm138 INTEGER NOT NULL DEFAULT 0,

                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
                );

                CREATE UNIQUE INDEX IF NOT EXISTS UX_Students_LRN_Active
                ON Students (LRN)
                WHERE IsDeleted = 0;


                -- SECTIONS TABLE
                CREATE TABLE IF NOT EXISTS Sections
                (
                    SectionId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SectionName TEXT NOT NULL,
                    GradeLevel TEXT NOT NULL,
                    SchoolYear TEXT NOT NULL,
                    Capacity INTEGER NOT NULL DEFAULT 40,
                    IsActive INTEGER NOT NULL DEFAULT 1,

                    UNIQUE (SectionName, GradeLevel, SchoolYear)
                );


                -- SAMPLE SECTIONS
                INSERT OR IGNORE INTO Sections
                    (SectionName, GradeLevel, SchoolYear)
                VALUES
                    ('Section A', 'Grade 1', '2026-2027'),
                    ('Section B', 'Grade 1', '2026-2027'),

                    ('Section C', 'Grade 2', '2026-2027'),
                    ('Section D', 'Grade 2', '2026-2027'),

                    ('Section E', 'Grade 3', '2026-2027'),
                    ('Section F', 'Grade 3', '2026-2027'),

                    ('Section G', 'Grade 4', '2026-2027'),
                    ('Section H', 'Grade 4', '2026-2027'),

                    ('Section I', 'Grade 5', '2026-2027'),
                    ('Section J', 'Grade 5', '2026-2027'),

                    ('Section K', 'Grade 6', '2026-2027'),
                    ('Section L', 'Grade 6', '2026-2027');


                -- ENROLLMENTS TABLE
                CREATE TABLE IF NOT EXISTS Enrollments
                (
                    EnrollmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER NOT NULL,
                    SectionId INTEGER NOT NULL,
                    SchoolYear TEXT NOT NULL,
                    EnrollmentDate TEXT NOT NULL DEFAULT (date('now')),
                    Status TEXT NOT NULL DEFAULT 'Enrolled',

                    FOREIGN KEY (StudentId)
                        REFERENCES Students(StudentId),

                    FOREIGN KEY (SectionId)
                        REFERENCES Sections(SectionId),

                    UNIQUE (StudentId, SchoolYear)
                );


                -- ASSESSMENTS TABLE
                CREATE TABLE IF NOT EXISTS Assessments
                (
                    AssessmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                    EnrollmentId INTEGER NOT NULL UNIQUE,
                    TotalFees REAL NOT NULL DEFAULT 0,
                    Discount REAL NOT NULL DEFAULT 0,
                    AssessmentDate TEXT NOT NULL DEFAULT (date('now')),

                    FOREIGN KEY (EnrollmentId)
                        REFERENCES Enrollments(EnrollmentId),

                    CHECK (TotalFees >= 0),
                    CHECK (Discount >= 0 AND Discount <= TotalFees)
                );


                -- PAYMENTS TABLE
                CREATE TABLE IF NOT EXISTS Payments
                (
                    PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
                    AssessmentId INTEGER NOT NULL,
                    Amount REAL NOT NULL,
                    PaymentDate TEXT NOT NULL DEFAULT (datetime('now')),
                    PaymentMethod TEXT NOT NULL,
                    ReferenceNumber TEXT NULL,

                    FOREIGN KEY (AssessmentId)
                        REFERENCES Assessments(AssessmentId),

                    CHECK (Amount > 0)
                );


                -- INDEXES
                CREATE INDEX IF NOT EXISTS IX_Enrollments_Student
                ON Enrollments(StudentId);

                CREATE INDEX IF NOT EXISTS IX_Payments_Date
                ON Payments(PaymentDate);

                ";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = createTablesSql;
                    command.ExecuteNonQuery();
                }

                // CHECK SECTIONS CAPACITY COLUMN
                EnsureColumnExists(
                    connection,
                    "Sections",
                    "Capacity",
                    "INTEGER NOT NULL DEFAULT 40"
                );

                // CHECK STUDENTS RELATIONSHIP COLUMN
                EnsureColumnExists(
                    connection,
                    "Students",
                    "Relationship",
                    "TEXT NOT NULL DEFAULT ''"
                );

                // CHECK STUDENT DOCUMENT COLUMNS
                EnsureColumnExists(
                    connection,
                    "Students",
                    "HasBirthCertificate",
                    "INTEGER NOT NULL DEFAULT 0"
                );

                EnsureColumnExists(
                    connection,
                    "Students",
                    "HasGoodMoral",
                    "INTEGER NOT NULL DEFAULT 0"
                );

                EnsureColumnExists(
                    connection,
                    "Students",
                    "HasForm138",
                    "INTEGER NOT NULL DEFAULT 0"
                );

                // CHECK STUDENT TYPE COLUMNS
                EnsureColumnExists(
                    connection,
                    "Students",
                    "StudentType",
                    "TEXT NOT NULL DEFAULT 'New Student'"
                );

                EnsureColumnExists(
                    connection,
                    "Students",
                    "PreviousSchool",
                    "TEXT NULL"
                );

                EnsureColumnExists(
                    connection,
                    "Students",
                    "PreviousSchoolYear",
                    "TEXT NULL"
                );
            }
        }

        // CHECK IF A COLUMN EXISTS
        private void EnsureColumnExists(
            SqliteConnection connection,
            string tableName,
            string columnName,
            string columnDefinition)
        {
            bool columnExists = false;

            using (var checkCommand = connection.CreateCommand())
            {
                checkCommand.CommandText =
                    $"PRAGMA table_info({tableName});";

                using (var reader = checkCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == columnName)
                        {
                            columnExists = true;
                            break;
                        }
                    }
                }
            }

            if (!columnExists)
            {
                using (var alterCommand = connection.CreateCommand())
                {
                    alterCommand.CommandText =
                        $"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnDefinition};";

                    alterCommand.ExecuteNonQuery();
                }
            }
        }
    }
}
