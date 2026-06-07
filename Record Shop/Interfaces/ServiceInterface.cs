using Record_Shop.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Record_Shop.Service
{
    public interface IAlbumService
    {
        // Update these to Task<> to match your Controller and Repository
        Task<IEnumerable<Album>> GetAllAsync();
        Task<Album?> GetByIdAsync(int id);
        Task AddAsync(Album album);
        Task UpdateAsync(Album album);
        Task DeleteAsync(int id);
        
        // Add the filter methods as well
        Task<IEnumerable<Album>> GetByArtistAsync(string artist);
        Task<IEnumerable<Album>> GetByYearAsync(int year);
        Task<IEnumerable<Album>> GetByGenreAsync(string genre);
        Task<Album?> GetByNameAsync(string name);
    }
}
