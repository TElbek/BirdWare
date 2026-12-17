using BirdWare.Controllers;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Moq;

namespace BirdWare.Test.Controllers
{
    public class ForskelControllerTest
    {
        private readonly Mock<IForskelQueries> forskelQueriesMock = new();
        private readonly ForskelController forskelController;

        public ForskelControllerTest()
        {
            forskelQueriesMock.Setup(x => x.GetForskelIAar()).Returns(Task.FromResult<Tag[]>);
            forskelQueriesMock.Setup(x => x.GetForskelSidsteAar()).Returns(Task.FromResult<Tag[]>);
            forskelController = new ForskelController(forskelQueriesMock.Object);
        }

        [Fact]
        public async Task IAarTest()
        {
            forskelController.ForskelIAar();
            forskelQueriesMock.Verify(x => x.GetForskelIAar(), Times.Once);
            forskelQueriesMock.Verify(x => x.GetForskelSidsteAar(), Times.Never);
        }

        [Fact]
        public async Task SidsteAarTest()
        {
            forskelController.ForskelSidsteAar();
            forskelQueriesMock.Verify(x => x.GetForskelSidsteAar(), Times.Once);
            forskelQueriesMock.Verify(x => x.GetForskelIAar(), Times.Never);
        }
    }
}