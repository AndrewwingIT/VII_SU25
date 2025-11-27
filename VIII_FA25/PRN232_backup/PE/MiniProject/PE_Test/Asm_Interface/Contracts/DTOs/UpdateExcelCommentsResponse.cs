namespace Asm_Interface.Contracts.DTOs
{
    public class UpdateExcelCommentsResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ExcelFilePath { get; set; } = string.Empty;
    }
}
