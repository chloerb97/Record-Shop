using Record_Shop.Model;
using Record_Shop.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Record_Shop.Service
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;

        public AlbumService(IAlbumRepository albumRepository)
        {
            _albumRepository = albumRepository;
        }

        public async Task<IEnumerable<Album>> GetAllAsync() => await _albumRepository.GetAllAsync();

        public async Task<Album?> GetByIdAsync(int id) => await _albumRepository.GetByIdAsync(id);

        public async Task AddAsync(Album album) => await _albumRepository.AddAsync(album);

        public async Task UpdateAsync(Album album) => await _albumRepository.UpdateAsync(album);

        public async Task DeleteAsync(int id) => await _albumRepository.DeleteAsync(id);

        public async Task<IEnumerable<Album>> GetByArtistAsync(string artist) => await _albumRepository.GetByArtistAsync(artist);

        public async Task<IEnumerable<Album>> GetByYearAsync(int year) => await _albumRepository.GetByYearAsync(year);

        public async Task<IEnumerable<Album>> GetByGenreAsync(string genre) => await _albumRepository.GetByGenreAsync(genre);

        public async Task<Album?> GetByNameAsync(string name) => await _albumRepository.GetByNameAsync(name);
    }
}
