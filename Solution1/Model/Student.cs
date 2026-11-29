using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Student
    {

        public int StudentId { get; set; }
        public string LRN { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNo { get; set; }
        public string GuardianName { get; set; }
        public string Relationship { get; set; }
        public string GuardianContact { get; set; }
        public string Address { get; set; }
        // Additional properties for student enrollment
        public string StudentType { get; set; } = "New Student";
        public string PreviousSchool { get; set; }
        public string PreviousSchoolYear { get; set; }
        // Additional properties for student enrollment
        public bool HasBirthCertificate { get; set; }
        public bool HasGoodMoral { get; set; }
        public bool HasForm138 { get; set; }




        public string FullName =>
            $"{LastName}, {FirstName}" + (string.IsNullOrWhiteSpace(MiddleName) ? "" : " " + MiddleName);
    }
}

