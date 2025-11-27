using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;
using Services;

namespace PRN231_SP24B3_PE_SE1234.Controllers
{
    [Authorize]
    [Route("api/Song")]
    [ApiController]
    public class SongsController : ControllerBase
    {
        private readonly SongService _service;

        public SongsController(SongService service)
        {
            _service = service;
        }

        // GET: api/Songs
        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<IEnumerable<Song>>> GetSongs()
        {
            return await _service.GetAllAsync();
        }

        // GET: api/Songs/5
        [HttpGet("{id}")]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<Song>> GetSong(int id)
        {
            var song = await _service.GetByIdAsync(id);

            if (song == null)
            {
                return NotFound();
            }

            return song;
        }

        // PUT: api/Songs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> PutSong(int id, [FromBody] Song song)
        {
            if (id != song.SongID)
            {
                return BadRequest();
            }

            song.SongID = id;

            await _service.UpdateAsync(song);

            return NoContent();
        }

        // POST: api/Songs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<Song>> PostSong(Song song)
        {
            await _service.CreateAsync(song);

            return CreatedAtAction("GetSong", new { id = song.SongID }, song);
        }

        // DELETE: api/Songs/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> DeleteSong(int id)
        {
            var song = await _service.GetByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }

            await _service.DeleteAsync(id);
  

            return NoContent();
        }

        [HttpGet("Search")]
        [EnableQuery]
        [Authorize(Roles = "2")]
        public async Task<ActionResult<IEnumerable<Song>>> GetSongOData()
        {
            return await _service.GetAllAsync();
        }
    }
}
