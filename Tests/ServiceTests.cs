using NUnit.Framework;
using Record_Shop.Service;
using Moq;
using Record_Shop.Model;

namespace Record_Shop.Tests
{
    public class ServiceTests
    {
        private AlbumService _albumService;
        private Mock<IAlbumModel> _albumModelMoq;

        [SetUp]
        public void Setup()
        {
            _albumModelMoq = new Mock<IAlbumModel>();
            _albumService = new AlbumService(_albumModelMoq.Object);
        }

        [Test]
    }
}
