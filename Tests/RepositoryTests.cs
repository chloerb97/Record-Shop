using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Record_Shop.Model;
using Record_Shop.Repository;
using RecordShop.API.Data;

namespace Record_Shop.Tests

{
    public class RepositoryTests
    {
        [Test]
        public void GetAllDB()
        {
            //arrange
            var options = new DbContextOptionsBuilder<AppDbContext>() // sets up settings my app uses to connect to work and with database
                .UseInMemoryDatabase(databaseName: "AlbumTestDb") // name of fake database
                .Options;
            var context = new AppDbContext(options); //  reates actual ED Core database context

            context.Albums.Add(new Album { Id = 1, Name = "Album 1" }); // adds fake album into the in-memory database
            context.SaveChanges();

            var repo = new AlbumRepository(context); // creates your repository. Injects same database context into it

            //Act 
            var result = repo.GetAll(); // calls repository method

            //Assert
            Assert.That(result.Count, Is.EqualTo(1)); // checks if test passed
        }
    }
}
