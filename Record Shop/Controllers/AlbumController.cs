using Microsoft.AspNetCore.Mvc;
using Record_Shop.Model;
using Record_Shop.Service;

using Microsoft.AspNetCore.Mvc;

using Record_Shop.Model;

using Record_Shop.Service;

namespace Record_Shop.Controllers

{

    [ApiController]

    [Route("api/[controller]")] // Convention: api/album

    public class AlbumController : ControllerBase

    {

        private readonly IAlbumService _albumService;



        public AlbumController(IAlbumService albumService)

        {

            _albumService = albumService;

        }



        // --- CRUD Operations ---



        [HttpGet]

        public async Task<IActionResult> GetAll() => Ok(await _albumService.GetAllAsync());



        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)

        {

            var album = await _albumService.GetByIdAsync(id);

            return album == null ? NotFound() : Ok(album);

        }



        [HttpPost]

        public async Task<IActionResult> Add(Album album)

        {

            await _albumService.AddAsync(album);

            return CreatedAtAction(nameof(GetById), new { id = album.Id }, album);

        }



        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, Album album)

        {

            if (id != album.Id) return BadRequest("ID mismatch");



            // 1. Check if it exists first

            var existingAlbum = await _albumService.GetByIdAsync(id);

            if (existingAlbum == null)

            {

                return NotFound($"Album with ID {id} not found.");

            }



            // 2. Proceed with update

            await _albumService.UpdateAsync(album);

            return NoContent();

        }



        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)

        {

            await _albumService.DeleteAsync(id);

            return NoContent();

        }



        // --- Query/Filter Operations ---



        [HttpGet("artist/{artist}")]

        public async Task<IActionResult> GetByArtist(string artist) => Ok(await _albumService.GetByArtistAsync(artist));



        [HttpGet("year/{year}")]

        public async Task<IActionResult> GetByYear(int year) => Ok(await _albumService.GetByYearAsync(year));



        [HttpGet("genre/{genre}")]

        public async Task<IActionResult> GetByGenre(string genre) => Ok(await _albumService.GetByGenreAsync(genre));



        [HttpGet("name/{name}")]

        public async Task<IActionResult> GetByName(string name)

        {

            var album = await _albumService.GetByNameAsync(name);

            return album == null ? NotFound() : Ok(album);

        }

        [HttpGet("test-error")]
        public IActionResult TriggerError()
        {
            throw new Exception("This is a forced error!");
        }

    }

}

