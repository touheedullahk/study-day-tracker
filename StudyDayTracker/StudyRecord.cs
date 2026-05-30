using System;

namespace StudyDayTracker
{
    /// <summary>
    /// Represents one study activity entered by the user.
    /// This class demonstrates object-oriented programming by storing related data in one object.
    /// </summary>
    public class StudyRecord
    {
        public string StudentName { get; set; }
        public string Subject { get; set; }
        public int Minutes { get; set; }
        public string Mood { get; set; }
        public DateTime StudyDate { get; set; }

        public override string ToString()
        {
            return string.Format(
                "{0} | {1} | {2} minutes | {3} | {4:dd/MM/yyyy}",
                StudentName,
                Subject,
                Minutes,
                Mood,
                StudyDate);
        }
    }
}
