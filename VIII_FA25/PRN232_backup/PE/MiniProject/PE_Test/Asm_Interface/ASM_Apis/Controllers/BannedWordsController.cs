using Asm_Interface.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;
using Service.Services;

namespace ASM_Apis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BannedWordsController : ControllerBase
    {
        private readonly BannedWordIOService _bannedWordService;

        public BannedWordsController()
        {
            _bannedWordService = new BannedWordIOService();
        }

        [HttpPost("load")]
        public ActionResult<LoadBannedWordsResponse> LoadBannedWords([FromBody] LoadBannedWordsRequest request)
        {
            try
            {
                var words = _bannedWordService.LoadWordsFromFile(request.FilePath);
                
                return Ok(new LoadBannedWordsResponse
                {
                    Success = true,
                    BannedWords = words,
                    Message = $"Loaded {words.Count} banned words successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new LoadBannedWordsResponse
                {
                    Success = false,
                    Message = $"Error loading banned words: {ex.Message}"
                });
            }
        }

        [HttpPost("create-sample-txt")]
        public ActionResult CreateSampleTxt([FromBody] string filePath)
        {
            try
            {
                _bannedWordService.CreateSampleTxt(filePath);
                return Ok(new { Success = true, Message = "Sample TXT file created" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create-sample-excel")]
        public ActionResult CreateSampleExcel([FromBody] string filePath)
        {
            try
            {
                _bannedWordService.CreateSampleExcel(filePath);
                return Ok(new { Success = true, Message = "Sample Excel file created" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("create-sample-docx")]
        public ActionResult CreateSampleDocx([FromBody] string filePath)
        {
            try
            {
                _bannedWordService.CreateSampleDocx(filePath);
                return Ok(new { Success = true, Message = "Sample DOCX file created" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }
    }
}
