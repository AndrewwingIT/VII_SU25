namespace Service.Model
{
    public class ExamArchiveInfo
    {
        public string ExamName { get; set; } = string.Empty;
        public string ExcelFilePath { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public List<StudentSubmissionInfo> Students { get; set; } = new List<StudentSubmissionInfo>();
    }

    public class StudentSubmissionInfo
    {
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string SolutionZipPath { get; set; } = string.Empty;
        public bool IsExtracted { get; set; }
    }
}
