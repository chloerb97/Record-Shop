using Record_Shop.Model;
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
        public List<Album> GetAll()
        {
            var jsonAlbums = File.ReadAllText("ResourceScope\\albums.json");
            var albums = JsonSerializer.Deserialize<List<Album>>(jsonAlbums);
            return albums;
        }
    
    }
}
