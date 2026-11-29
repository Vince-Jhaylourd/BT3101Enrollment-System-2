
using System;

namespace Model
{
    public class Section
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public string GradeLevel { get; set; }
        public string SchoolYear { get; set; }
        public int Capacity { get; set; }
        public int IsActive { get; set; }

        // Number of currently enrolled students
        public int EnrolledCount { get; set; }

        // Remaining available slots
        public int AvailableCapacity
        {
            get
            {
                return Math.Max(0, Capacity - EnrolledCount);
            }
        }

        // Checks whether the section is full
        public bool IsFull
        {
            get
            {
                return EnrolledCount >= Capacity;
            }
        }

        // Text displayed in the Section ComboBox
        public string DisplayText
        {
            get
            {
                if (IsFull)
                {
                    return $"{SectionName} | Capacity: {Capacity} | Enrolled: {EnrolledCount} | FULL";
                }

                return $"{SectionName} | Capacity: {Capacity} | Enrolled: {EnrolledCount} | Available: {AvailableCapacity}";
            }
        }
    }
}
