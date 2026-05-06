using Record_Shop.Model;
using RecordShop.API.Data;
using System.Runtime.Versioning;
using System.Text.Json;

namespace Record_Shop.Repository
{
    public interface IAlbumRepository
    {
        List<Album> GetAll();
    }
    public class AlbumRepository : IAlbumRepository
    {
        private readonly AppDbContext _context; // gives repository a way to talk to the database throughout the class

        public AlbumRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Album> GetAll()
        {
            var jsonAlbums = File.ReadAllText("ResourceScope\\albums.json");
            var albums = JsonSerializer.Deserialize<List<Album>>(jsonAlbums);
            return albums;
        }
    
    }
}
