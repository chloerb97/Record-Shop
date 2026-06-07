using NUnit.Framework;
using Moq;
using Shouldly;
using Microsoft.AspNetCore.Mvc;
using Record_Shop.Controllers;
using Record_Shop.Service;
using Record_Shop.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Record_Shop.Tests
{
    [TestFixture]
    public class AlbumControllerTests
    {
        private Mock<IAlbumService> _mockService;
        private AlbumController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IAlbumService>();
            _controller = new AlbumController(_mockService.Object);
        }

        [Test]
        public async Task GetAll_ReturnsOkWithAlbums()
        {
            // Arrange
            var albums = new List<Album>
            {
                new Album { Id = 1, Title = "Album 1" },
                new Album { Id = 2, Title = "Album 2" }
            };

            _mockService.Setup(s => s.GetAllAsync())
                        .ReturnsAsync(albums);

            // Act
            var result = await _controller.GetAll() as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
        }

        [Test]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            // Arrange
            var album = new Album { Id = 1, Title = "Test Album" };
            
            _mockService.Setup(s => s.GetByIdAsync(1))
                        .ReturnsAsync(album);

            // Act
            var result = await _controller.GetById(1) as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
            result.Value.ShouldBe(album);
        }

        [Test]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetByIdAsync(99))
                        .ReturnsAsync((Album?)null);

            // Act
            var result = await _controller.GetById(99);

            // Assert
            result.ShouldBeOfType<NotFoundResult>();
        }

        [Test]
        public async Task Add_ReturnsCreatedAtAction()
        {
            // Arrange
            var newAlbum = new Album { Id = 3, Title = "New Album" };

            // Act
            var result = await _controller.Add(newAlbum) as CreatedAtActionResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(201);
            result.ActionName.ShouldBe(nameof(_controller.GetById));
        }

        [Test]
        public async Task GetByArtist_ReturnsOkWithAlbums()
        {
            // Arrange
            var artist = "J Dilla";
            var albums = new List<Album> { new Album { Id = 1, Artist = "J Dilla" } };
            _mockService.Setup(s => s.GetByArtistAsync(artist)).ReturnsAsync(albums);

            // Act
            var result = await _controller.GetByArtist(artist) as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
            result.Value.ShouldBe(albums);
        }
        [Test]
        public async Task GetByYear_ReturnsOkWithAlbums()
        {
            // Arrange
            var year = 1997;
            var albums = new List<Album> { new Album { Id = 2, ReleaseYear = 1997 } };
            _mockService.Setup(s => s.GetByYearAsync(year)).ReturnsAsync(albums);

            // Act
            var result = await _controller.GetByYear(year) as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
            result.Value.ShouldBe(albums);
        }

        [Test]
        public async Task GetByGenre_ReturnsOkWithAlbums()
        {
            // Arrange
            var genre = "HipHop";
            var albums = new List<Album> { new Album { Id = 1, Genre = "HipHop" } };
            _mockService.Setup(s => s.GetByGenreAsync(genre)).ReturnsAsync(albums);

            // Act
            var result = await _controller.GetByGenre(genre) as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
            result.Value.ShouldBe(albums);
        }

        [Test]
        public async Task GetByName_ReturnsOkWithAlbum()
        {
            // Arrange
            var name = "Donuts";
            var album = new Album { Id = 1, Title = "Donuts" };
            _mockService.Setup(s => s.GetByNameAsync(name)).ReturnsAsync(album);

            // Act
            var result = await _controller.GetByName(name) as OkObjectResult;

            // Assert
            result.ShouldNotBeNull();
            result.StatusCode.ShouldBe(200);
            result.Value.ShouldBe(album);
        }

        [Test]
        public async Task GetByName_NonExistingName_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetByNameAsync("Fake"))
                        .ReturnsAsync((Album?)null);

            // Act
            var result = await _controller.GetByName("Fake");

            // Assert
            result.ShouldBeOfType<NotFoundResult>();
        }
    }
}