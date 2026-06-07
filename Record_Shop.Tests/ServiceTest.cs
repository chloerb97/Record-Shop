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
        [Test]
        public async Task GetByArtistAsync_ReturnsAlbums()
        {
            // Arrange
            var artist = "J Dilla";
            var albums = new List<Album> { new Album { Id = 1, Artist = "J Dilla" } };
            _mockRepo.Setup(r => r.GetByArtistAsync(artist)).ReturnsAsync(albums);

            // Act
            var result = await _service.GetByArtistAsync(artist);

            // Assert
            result.ShouldBe(albums);
        }

        [Test]
        public async Task GetByYearAsync_ReturnsAlbums()
        {
            // Arrange
            var year = 1997;
            var albums = new List<Album> { new Album { Id = 2, ReleaseYear = 1997 } };
            _mockRepo.Setup(r => r.GetByYearAsync(year)).ReturnsAsync(albums);

            // Act
            var result = await _service.GetByYearAsync(year);

            // Assert
            result.ShouldBe(albums);
        }

        [Test]
        public async Task GetByGenreAsync_ReturnsAlbums()
        {
            // Arrange
            var genre = "HipHop";
            var albums = new List<Album> { new Album { Id = 1, Genre = "HipHop" } };
            _mockRepo.Setup(r => r.GetByGenreAsync(genre)).ReturnsAsync(albums);

            // Act
            var result = await _service.GetByGenreAsync(genre);

            // Assert
            result.ShouldBe(albums);
        }

        [Test]
        public async Task GetByNameAsync_ReturnsAlbum()
        {
            // Arrange
            var name = "Donuts";
            var album = new Album { Id = 1, Title = "Donuts" };
            _mockRepo.Setup(r => r.GetByNameAsync(name)).ReturnsAsync(album);

            // Act
            var result = await _service.GetByNameAsync(name);

            // Assert
            result.ShouldBe(album);
        }
    }
}