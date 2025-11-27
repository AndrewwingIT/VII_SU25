namespace Asm_Interface.Contracts.DTOs
{
    public class PackageAndUploadRequest
    {
        public string ExamName { get; set; } = string.Empty;
        public string ExcelFilePath { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public List<SubmissionDto> ValidSubmissions { get; set; } = new List<SubmissionDto>();
        public List<StudentInfoDto> Students { get; set; } = new List<StudentInfoDto>();
    }

    public class StudentInfoDto
    {
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string SolutionZipPath { get; set; } = string.Empty;
        public bool IsExtracted { get; set; }
    }
}
