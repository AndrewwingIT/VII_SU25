namespace Asm_Interface.Models
{
	public class StudentSubmissionInfo
	{
		public string StudentId { get; set; } = string.Empty;
		public string FolderName { get; set; } = string.Empty;
		public string SolutionZipPath { get; set; } = string.Empty;
		public string ExtractedSolutionPath { get; set; } = string.Empty;
		public bool IsExtracted { get; set; }
		public bool HasSolution { get; set; }
		public bool HasSlnFile { get; set; } = false;
		public string SlnFilePath { get; set; } = string.Empty;
		public string ErrorMessage { get; set; } = string.Empty;
	}

	public class ExamArchiveInfo
	{
		public string ArchivePath { get; set; } = string.Empty;
		public string ExamName { get; set; } = string.Empty;
		public string ExtractedRootPath { get; set; } = string.Empty;
		public string SubmissionsFolderPath { get; set; } = string.Empty;
		public string ExcelFilePath { get; set; } = string.Empty;
		public string SqlFilePath { get; set; } = string.Empty;
		public string PdfFilePath { get; set; } = string.Empty;
		public List<StudentSubmissionInfo> Students { get; set; } = new();
		public int TotalStudents => Students.Count;
		public int ExtractedStudents => Students.Count(s => s.IsExtracted);
		public int StudentsWithSolution => Students.Count(s => s.HasSolution);
		public int StudentsWithSourceCode => Students.Count(s => s.HasSlnFile);
	}
}