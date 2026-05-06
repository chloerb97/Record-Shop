using Microsoft.AspNetCore.Mvc;
using Record_Shop.Model;
using Record_Shop.Repository;
using Record_Shop.Service;

namespace Record_Shop.Controllers
{
   [ApiController]
   [Route("/albums")]
    public class AlbumController : ControllerBase
    {
        private readonly IAlbumService _albumService;
        public AlbumController(IAlbumService albumService)
        {
            _albumService = albumService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_albumService.GetAll());
        }
    }
}
