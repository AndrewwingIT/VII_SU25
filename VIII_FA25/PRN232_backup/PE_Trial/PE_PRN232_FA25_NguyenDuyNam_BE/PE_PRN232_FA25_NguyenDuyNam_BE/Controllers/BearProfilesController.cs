using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Query.Validator;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using Repositories.ModelExtensions;
using Repositories.Models;
using Services;
using System.ComponentModel.DataAnnotations;

namespace PE_PRN232_FA25_NguyenDuyNam_BE.Controllers
{
        public record CreateRequest
            (
                [Required(ErrorMessage = "modelName is required")]
                [RegularExpression(@"^([A-Z][a-z0-9]*)(?:\s+[A-Z][a-z0-9]*)*$",
                ErrorMessage = "modelName must contain only letters/numbers and begin with capital letter, separated by spaces and bettween 4- 50 characters")]
                string BearName,

                [Required(ErrorMessage = "material is required")]
                string BearWeight,

                [Required(ErrorMessage = "bearweight is required")]
                [Range(201, int.MaxValue, ErrorMessage = "bearweight must be greater than 200")]
                int Stock

            );

    [Authorize]
    [Route("BearProfiles")]
    [ApiController]
    public class BearProfilesController : ControllerBase
    {
        private readonly BearProfileService _service;

        public BearProfilesController(BearProfileService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<IEnumerable<BearProfile>>> GetBearProfiles()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<BearProfile>> GetBearProfile(int id)
        {
            var bearProfile = await _service.GetByIdAsync(id);

            if (bearProfile == null)
            {
                return NotFound();
            }

            return bearProfile;
        }

        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> PutBearProfile(int id, [FromBody] BearProfile bearProfile)
        {
            if (id != bearProfile.BearProfileId)
            {
                return BadRequest();
            }

            bearProfile.BearProfileId = id;

            await _service.UpdateAsync(bearProfile);

            return NoContent();
        }

        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<BearProfile>> PostBearProfile(BearProfile bearProfile)
        {
            await _service.CreateAsync(bearProfile);

            return CreatedAtAction("GetBearProfile", new { id = bearProfile.BearProfileId }, bearProfile);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> DeleteBearProfile(int id)
        {
            var bearProfile = await _service.GetByIdAsync(id);
            if (bearProfile == null)
            {
                return NotFound();
            }

            await _service.DeleteAsync(id);


            return NoContent();
        }

        [HttpGet("Search")]
        [EnableQuery]
        [Authorize(Roles = "2, 3, 4")]
        public async Task<ActionResult<IEnumerable<BearProfile>>> GetSongOData()
        {
            return await _service.GetAllAsync();
        }
    }
}
