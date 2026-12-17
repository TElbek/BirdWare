using BirdWare.Controllers;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Moq;

namespace BirdWare.Test.Controllers
{
    public class AaretsgangControllerTest
    {
        private readonly Mock<IAaretsGangQuery> aaretsGangQueryMock = new();
        private readonly AaretsgangController aaretsgangController;

        public AaretsgangControllerTest()
        {
            aaretsGangQueryMock.Setup(x => x.GetAaretsGang()).Returns(Task.FromResult<Tag[]>);
            aaretsgangController = new AaretsgangController(aaretsGangQueryMock.Object);
        }

        [Fact]
        public async Task GetAaretsGangTest()
        {
            aaretsgangController.GetAaretsGang();
            aaretsGangQueryMock.Verify(x => x.GetAaretsGang(), Times.Once);
        }
    }
}
