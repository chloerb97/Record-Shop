using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Record_Shop.Model;
using Record_Shop.Repository;
using RecordShop.API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Record_Shop.Tests
{
    [TestFixture]
    public class RepositoryTests
    {
        private AppDbContext _context;
        private AlbumRepository _repo;

        [SetUp]
        public void Setup()
        {
            // Configure EF Core to use an In-Memory database unique to this test
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repo = new AlbumRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            // Clean up the database context after each test
            _context.Dispose();
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllAlbums()
        {
            // Arrange
            _context.Albums.AddRange(new List<Album>
            {
                new Album { Id = 1, Title = "Album 1" },
                new Album { Id = 2, Title = "Album 2" }
            });
            await _context.SaveChangesAsync();

            // Act
            var result = await _repo.GetAllAsync();

            // Assert
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsCorrectAlbum()
        {
            // Arrange
            _context.Albums.Add(new Album { Id = 1, Title = "Test Album" });
            await _context.SaveChangesAsync();

            // Act
            var result = await _repo.GetByIdAsync(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Test Album"));
        }
    }
}