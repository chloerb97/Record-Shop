using System;
using Record_Shop.Model;
using Record_Shop.Repository;

namespace Record_Shop.Service
{
    public interface IAlbumService
    {
        public interface ISpellService
        {
            public List<Album> GetAllAlbums();
        }
        public class AlbumService : IAlbumService
        {
            private readonly IAlbumRepository _albumRepository;
            public AlbumService(IAlbumRepository albumRepository)
            {
                _albumRepository = albumRepository;
            }
            public List<Album> GetAllAlbums()
            {
                return _albumRepository.GetAll();
            }
        }
    }
}
    
