using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TourWebAPI.Controllers;
using TourWebAPI.Models;
using TourWebAPI.Services;
using TourWebAPI.DTO;
namespace TourTest
{
    public class TourUnitTest
       
    {
        [Fact]
        public async Task TestAllTourAPI()
        {
            // Arrange
        //    int altitude = 150;
            var expectedPlaces = new List<Place>
{
     new Place { Name = "HillPlace1", Desc = "HillDesc1", Altitude = 200 },
     new Place { Name = "HillPlace2", Desc = "HillDesc2", Altitude = 300 }
};
            var mockService = new Mock<ITouristService>();

            mockService.Setup(service => service.GetAllPlaces())

                .ReturnsAsync(expectedPlaces);


            var controller = new TouristController(mockService.Object);
            var result = await controller.GetAllPlaces();
//Assert
var actionResult = Assert.IsType<ActionResult<IEnumerable<TouristResponseDTO>>>(result);

var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            Assert.Equal(200, okResult.StatusCode);
        }
    }
}
