using NUnit.Framework;
using Record_Shop.Controllers;
using Record_Shop.Service;
using Moq;
using Shouldly;


namespace Record_Shop.Tests
{
    public class ControllerTests
    {
        private AlbumController _albumController;
        private Mock<IAlbumService> _albumServiceMoq;

        [SetUp]
        public void Setup()
        {
            _albumServiceMoq = new Mock<IAlbumService>();
            _albumController = new AlbumController(_albumServiceMoq.Object);
        }

        [Test]



    }
}
