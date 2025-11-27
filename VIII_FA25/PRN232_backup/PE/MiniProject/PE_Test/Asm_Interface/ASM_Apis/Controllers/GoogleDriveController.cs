using Asm_Interface.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;
using Service.Services;

namespace ASM_Apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoogleDriveController : ControllerBase
    {
        private readonly GoogleDriveService _driveService;

        public GoogleDriveController()
        {
            _driveService = new GoogleDriveService();
        }

        [HttpPost("initialize")]
        public async Task<ActionResult<GoogleDriveInitResponse>> Initialize()
        {
            try
            {
                var success = await _driveService.InitializeAsync();
                
                return Ok(new GoogleDriveInitResponse
                {
                    Success = success,
                    Message = success ? "Google Drive initialized successfully" : "Failed to initialize Google Drive. Check credentials.json"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GoogleDriveInitResponse
                {
                    Success = false,
                    Message = $"Error initializing Google Drive: {ex.Message}"
                });
            }
        }

        [HttpPost("upload")]
        public async Task<ActionResult<GoogleDriveUploadResponse>> UploadFile([FromBody] GoogleDriveUploadRequest request)
        {
            try
            {
                if (!_driveService.IsInitialized)
                {
                    return BadRequest(new GoogleDriveUploadResponse
                    {
                        Success = false,
                        Message = "Google Drive not initialized. Call /initialize first."
                    });
                }

                var webViewLink = await _driveService.UploadFileAsync(request.FilePath, request.FileName);
                
                if (webViewLink != null)
                {
                    return Ok(new GoogleDriveUploadResponse
                    {
                        Success = true,
                        WebViewLink = webViewLink,
                        Message = "File uploaded successfully"
                    });
                }
                else
                {
                    return BadRequest(new GoogleDriveUploadResponse
                    {
                        Success = false,
                        Message = "Upload failed"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new GoogleDriveUploadResponse
                {
                    Success = false,
                    Message = $"Error uploading file: {ex.Message}"
                });
            }
        }
    }
}
