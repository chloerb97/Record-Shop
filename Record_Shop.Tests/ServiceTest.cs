using NUnit.Framework;
using Record_Shop.Service;
using Moq;
using Record_Shop.Model;
using Shouldly;
using Record_Shop.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Record_Shop.Tests
{
    [TestFixture]
    public class ServiceTests
    {
        private Mock<IAlbumRepository> _mockRepo;
        private AlbumService _service;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IAlbumRepository>();
            _service = new AlbumService(_mockRepo.Object);
        }

        [Test]
        public async Task GetAllAsync_ReturnsAlbums()
        {
            // Arrange
            var testAlbums = new List<Album>
            {
                new Album { Id = 1, Title = "Album 1" },
                new Album { Id = 2, Title = "Album 2" }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync())
                     .ReturnsAsync(testAlbums);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.ShouldBe(testAlbums);
        }

        [Test]
        public async Task GetByIdAsync_ReturnsAlbum()
        {
            // Arrange
            var album = new Album { Id = 1, Title = "Test Album" };

            _mockRepo.Setup(repo => repo.GetByIdAsync(1))
                     .ReturnsAsync(album);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            result.ShouldBe(album);
        }
    }
}