namespace Asm_Interface.Contracts.DTOs
{
    public class ScanSubmissionsResponse
    {
        public List<SubmissionDto> Submissions { get; set; } = new();
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
