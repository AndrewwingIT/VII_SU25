using Asm_Interface.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;
using Service.Model;
using Service.Services;

namespace ASM_Apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageController : ControllerBase
    {
        private readonly ExamPackagingService _packagingService;
        private readonly GoogleDriveService _driveService;

        public PackageController()
        {
            _packagingService = new ExamPackagingService();
            _driveService = new GoogleDriveService();
        }

        [HttpPost("upload")]
        public async Task<ActionResult<PackageAndUploadResponse>> PackageAndUpload([FromBody] PackageAndUploadRequest request)
        {
            try
            {
                // Convert DTOs to service models
                var examArchive = new ExamArchiveInfo
                {
                    ExamName = request.ExamName,
                    ExcelFilePath = request.ExcelFilePath,
                    TotalStudents = request.TotalStudents,
                    Students = request.Students.Select(s => new StudentSubmissionInfo
                    {
                        StudentId = s.StudentId,
                        StudentName = s.StudentName,
                        SolutionZipPath = s.SolutionZipPath,
                        IsExtracted = s.IsExtracted
                    }).ToList()
                };

                var validSubmissions = request.ValidSubmissions.Select(s => new SubmissionResult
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

                // Package the submissions
                var packageZipPath = await _packagingService.PackageValidSubmissionsWithExcel(
                    examArchive,
                    validSubmissions,
                    null);

                // Initialize Google Drive
                var driveInitialized = await _driveService.InitializeAsync();
                if (!driveInitialized)
                {
                    var fileInfo = new FileInfo(packageZipPath);
                    return Ok(new PackageAndUploadResponse
                    {
                        Success = false,
                        Message = "Package created but Google Drive initialization failed. Check credentials.json",
                        PackageFilePath = packageZipPath,
                        FileSizeMB = fileInfo.Length / (1024.0 * 1024.0)
                    });
                }

                // Upload to Google Drive
                var driveLink = await _driveService.UploadFileAsync(
                    packageZipPath,
                    Path.GetFileName(packageZipPath));

                if (string.IsNullOrEmpty(driveLink))
                {
                    return BadRequest(new PackageAndUploadResponse
                    {
                        Success = false,
                        Message = "Failed to upload to Google Drive",
                        PackageFilePath = packageZipPath
                    });
                }

                // Get file size
                var packageFileInfo = new FileInfo(packageZipPath);
                var fileSizeMB = packageFileInfo.Length / (1024.0 * 1024.0);

                // Cleanup temp file
                try
                {
                    if (System.IO.File.Exists(packageZipPath))
                        System.IO.File.Delete(packageZipPath);
                }
                catch { }

                return Ok(new PackageAndUploadResponse
                {
                    Success = true,
                    DriveLink = driveLink,
                    PackageFilePath = Path.GetFileName(packageZipPath),
                    FileSizeMB = fileSizeMB,
                    Message = "Package uploaded successfully to Google Drive"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new PackageAndUploadResponse
                {
                    Success = false,
                    Message = $"Error packaging and uploading: {ex.Message}"
                });
            }
        }
    }
}
