using NUnit.Framework;
using Record_Shop.Service;
using Moq;
using Record_Shop.Model;
using Shouldly;
using Record_Shop.Repository;

namespace Record_Shop.Tests
{
    public class ServiceTests
    {
        [Test]
        public void GetAll_ReturnAlbums()
        {
            // Arrange
            var mockRepo = new Mock<IAlbumRepository>(); /// Repository is now fake
            var testAlbums = new List<Album>
            {
                new Album {Id = 1, Name = "Album 1"}, // expected fake data
                new Album {Id = 2, Name = "Album 2"}
            };

            mockRepo
                .Setup(repo => repo.GetAll()) // when GetAll() is called on the repository, return testAlbums
                .Returns(testAlbums); 

            var service = new AlbumService(mockRepo.Object); // create real AlbumService but give it a fake repository

            //Act
            var result = service.GetAll(); // calling real service method

            //Assert
            result.ShouldBeEquivalentTo(testAlbums);
    
        }
    }
}
