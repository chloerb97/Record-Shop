using System;
using Record_Shop.Model;
using Record_Shop.Repository;

namespace Record_Shop.Service
{
    public interface IAlbumService
    {
       public List<Album> GetAll();
    }
        public class AlbumService : IAlbumService
        {
            private readonly IAlbumRepository _albumRepository;
            public AlbumService(IAlbumRepository albumRepository)
            {
                _albumRepository = albumRepository;
            }
            public List<Album> GetAll()
            {
                return _albumRepository.GetAll();
            }
        }
    
}
    
