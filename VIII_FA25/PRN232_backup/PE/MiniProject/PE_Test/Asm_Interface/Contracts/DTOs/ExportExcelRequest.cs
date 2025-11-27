namespace Asm_Interface.Contracts.DTOs
{
    public class ExportExcelRequest
    {
        public List<SubmissionDto> Submissions { get; set; } = new();
        public string OutputPath { get; set; } = string.Empty;
        public bool ValidOnly { get; set; } = false;
    }
}
