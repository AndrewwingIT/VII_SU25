namespace Asm_Interface.Contracts.DTOs
{
    public class UpdateExcelCommentsRequest
    {
        public string ExcelFilePath { get; set; } = string.Empty;
        public List<SubmissionDto> Submissions { get; set; } = new List<SubmissionDto>();
    }
}
