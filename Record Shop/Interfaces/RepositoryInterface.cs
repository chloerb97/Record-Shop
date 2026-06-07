using Record_Shop.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Record_Shop.Repository
{
    public interface IAlbumRepository
    {
        // Basic CRUD
        Task<IEnumerable<Album>> GetAllAsync();
        Task<Album?> GetByIdAsync(int id);
        Task AddAsync(Album album);
        Task UpdateAsync(Album album);
        Task DeleteAsync(int id);

        // Filtering/Searching 
        Task<IEnumerable<Album>> GetByArtistAsync(string artist);
        Task<IEnumerable<Album>> GetByYearAsync(int year);
        Task<IEnumerable<Album>> GetByGenreAsync(string genre);
        Task<Album?> GetByNameAsync(string name);
    }
}
