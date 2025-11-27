using Asm_Interface.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;
using Service.Services;

namespace ASM_Apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly SubmissionScanService _scanService;

        public SubmissionsController()
        {
            _scanService = new SubmissionScanService();
        }

        [HttpPost("scan")]
        public ActionResult<ScanSubmissionsResponse> ScanSubmissions([FromBody] ScanSubmissionsRequest request)
        {
            try
            {
                var results = _scanService.ScanSubmissions(request.FolderPath, request.BannedWords);
                
                var response = new ScanSubmissionsResponse
                {
                    Success = true,
                    Message = $"Scanned {results.Count} submissions successfully",
                    Submissions = results.Select(r => new SubmissionDto
                    {
                        FilePath = r.FilePath,
                        FileName = r.FileName,
                        StudentId = r.StudentId,
                        StudentName = r.StudentName,
                        IsValid = r.IsValid,
                        IsDuplicate = r.IsDuplicate,
                        HasBannedWords = r.HasBannedWords,
                        BannedWordsFound = r.BannedWordsFound,
                        ViolationReason = r.ViolationReason,
                        Status = r.Status,
                        ContentHash = r.ContentHash
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new ScanSubmissionsResponse
                {
                    Success = false,
                    Message = $"Error scanning submissions: {ex.Message}"
                });
            }
        }
    }
}
