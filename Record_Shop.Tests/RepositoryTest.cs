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
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repo = new AlbumRepository(_context);
        }

        [TearDown]
        public void TearDown() => _context.Dispose();

        // Helper method to seed data on-demand
        private void SeedDatabase()
        {
            _context.Albums.AddRange(new List<Album>
            {
                new Album { Id = 1, Title = "Donuts", Artist = "J Dilla", Genre = "HipHop", ReleaseYear = 2006 },
                new Album { Id = 2, Title = "Baduizm", Artist = "Erykah Badu", Genre = "NeoSoul", ReleaseYear = 1997 },
                new Album { Id = 3, Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Pop Rock", ReleaseYear = 1977 },
                new Album { Id = 4, Title = "What's Going On?", Artist = "Marvin Gaye", Genre = "Soul", ReleaseYear = 1971 }
            });
            _context.SaveChanges();
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllAlbums()
        {
            SeedDatabase();
            var result = await _repo.GetAllAsync();
            Assert.That(result.Count(), Is.EqualTo(4));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsCorrectAlbum()
        {
            SeedDatabase();
            var result = await _repo.GetByIdAsync(1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Donuts"));
        }

        [Test]
        public async Task GetByArtistAsync_ShouldReturnCorrectData()
        {
            SeedDatabase();
            var result = await _repo.GetByArtistAsync("J Dilla");
            Assert.That(result.First().Title, Is.EqualTo("Donuts"));
        }

        [Test]
        public async Task GetByYearAsync_ShouldReturnCorrectData()
        {
            SeedDatabase();
            var result = await _repo.GetByYearAsync(1977);
            Assert.That(result.First().Title, Is.EqualTo("Rumours"));
        }

        [Test]
        public async Task GetByGenreAsync_ShouldReturnCorrectData()
        {
            // Arrange
            SeedDatabase();

            // Act
            var result = await _repo.GetByGenreAsync("Soul");
            var resultList = result.ToList(); // Materialize to list

            // Assert
            // If this fails, the message will tell us EXACTLY what was in the list
            var foundArtists = string.Join(", ", resultList.Select(a => a.Artist));
            Assert.That(resultList.Any(a => a.Artist == "Marvin Gaye"), Is.True,
                $"Expected Marvin Gaye, but the repository returned these artists: [{foundArtists}]");
        }

        [Test]
        public async Task GetByNameAsync_ShouldReturnCorrectData()
        {
            SeedDatabase();
            var result = await _repo.GetByNameAsync("Baduizm");
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ReleaseYear, Is.EqualTo(1997));
        }
       
        [Test]
        public async Task Debug_Check_What_Is_In_Database()
        {
            SeedDatabase();
            var allAlbums = await _repo.GetAllAsync();

            // Print everything to the Output window
            foreach (var album in allAlbums)
            {
                TestContext.WriteLine($"Album: {album.Title}, Genre: '{album.Genre}'");
            }

            Assert.That(allAlbums.Count(), Is.GreaterThan(0), "The database is empty!");
        }
    }
}