using NUnit.Framework;
using Record_Shop.Controllers;
using Record_Shop.Service;
using Moq;
using Shouldly;
using Record_Shop.Model;
using Microsoft.AspNetCore.Mvc;


namespace Record_Shop.Tests
{
    public class ControllerTests
    {

        [Test]
        public void GetAll_ReturnOk()
        {
            //Arrange
            var mockService = new Mock<IAlbumService>(); // creating fake service
            var testAlbums = new List<Album> // fake data
            {
                new Album { Id = 1, Name = "Album 1"}, // if everything works, this is what should return
                new Album { Id = 2, Name = "Album 2"}
            };
            
            mockService // when GetAll() is called, return testAlbums
                .Setup(service => service.GetAll())
                .Returns(testAlbums);

            var controller = new AlbumController(mockService.Object); // create the controller I'm testing. mockService.blah = the actual fake service instance
                                                                      // Inject faking dependency into controller

            //Act = run the code
            var result = (OkObjectResult)controller.GetAll(); // calls controller and casts result into OkObjectResult
                                                              // OkObjectResult = HTTP 200 (request succeeded) + data inside

            //Assert = check results
            result.StatusCode.ShouldBe(200); // checcks did we get HTTP 200 ok?
            result.Value.ShouldBeEquivalentTo(testAlbums); // checks if data is same as what we expected
        }

        [Test]
        public void GetAlbumById()
        {

        }


    }
}
