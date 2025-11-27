using Asm_Interface.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;
using Service.Model;
using Service.Services;

namespace ASM_Apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExcelController : ControllerBase
    {
        private readonly ExcelExportService _excelService;
        private readonly ExcelCommentUpdaterService _commentUpdaterService;

        public ExcelController()
        {
            _excelService = new ExcelExportService();
            _commentUpdaterService = new ExcelCommentUpdaterService();
        }

        [HttpPost("export")]
        public ActionResult<ExportExcelResponse> ExportToExcel([FromBody] ExportExcelRequest request)
        {
            try
            {
                var submissions = request.Submissions.Select(s => new SubmissionResult
                {
                    FilePath = s.FilePath,
                    FileName = s.FileName,
                    StudentId = s.StudentId,
                    StudentName = s.StudentName,
                    IsValid = s.IsValid,
                    IsDuplicate = s.IsDuplicate,
                    HasBannedWords = s.HasBannedWords,
                    BannedWordsFound = s.BannedWordsFound,
                    ViolationReason = s.ViolationReason,
                    Status = s.Status,
                    ContentHash = s.ContentHash
                }).ToList();

                string filePath;
                if (request.ValidOnly)
                {
                    filePath = _excelService.ExportValidSubmissions(submissions, request.OutputPath);
                }
                else
                {
                    filePath = _excelService.ExportAllSubmissions(submissions, request.OutputPath);
                }

                return Ok(new ExportExcelResponse
                {
                    Success = true,
                    FilePath = filePath,
                    Message = "Excel file exported successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ExportExcelResponse
                {
                    Success = false,
                    Message = $"Error exporting to Excel: {ex.Message}"
                });
            }
        }

        [HttpPost("update-comments")]
        public ActionResult<UpdateExcelCommentsResponse> UpdateComments([FromBody] UpdateExcelCommentsRequest request)
        {
            try
            {
                var submissions = request.Submissions.Select(s => new SubmissionResult
                {
                    FilePath = s.FilePath,
                    FileName = s.FileName,
                    StudentId = s.StudentId,
                    StudentName = s.StudentName,
                    IsValid = s.IsValid,
                    IsDuplicate = s.IsDuplicate,
                    IsSuspicious = s.IsSuspicious,
                    HasBannedWords = s.HasBannedWords,
                    BannedWordsFound = s.BannedWordsFound,
                    ViolationReason = s.ViolationReason,
                    Status = s.Status,
                    ContentHash = s.ContentHash,
                    HasSourceCode = s.HasSourceCode
                }).ToList();

                var updatedFilePath = _commentUpdaterService.UpdateCommentsToExcel(
                    request.ExcelFilePath,
                    submissions);

                return Ok(new UpdateExcelCommentsResponse
                {
                    Success = true,
                    ExcelFilePath = updatedFilePath,
                    Message = "Excel comments updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new UpdateExcelCommentsResponse
                {
                    Success = false,
                    Message = $"Error updating Excel comments: {ex.Message}"
                });
            }
        }
    }
}
