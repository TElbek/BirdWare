using BirdWare.Controllers;
using BirdWare.Domain.Models;
using BirdWare.Interfaces;
using Moq;

namespace BirdWare.Test.Controllers
{
    public class FugleturAnalyseControllerTest
    {
        private readonly Mock<IFugleturAnalyseHandler> fugleturAnalyseHandler = new();
        private readonly FugleturAnalyseController fugleturAnalyseController;

        public FugleturAnalyseControllerTest()
        {
            fugleturAnalyseHandler.Setup(x => x.Analyser(It.IsAny<long>(), It.IsAny<AnalyseTyper>())).Returns(Task.FromResult<IEnumerable<TripAnalysisResult>>([]));
            fugleturAnalyseController = new FugleturAnalyseController(fugleturAnalyseHandler.Object);
        }

        [Fact]
        public async Task AnalyserFugleturTest()
        {
            await fugleturAnalyseController.AnalyserFugletur(1, AnalyseTyper.FoersteObsIDatabasen);
            fugleturAnalyseHandler.Verify(x => x.Analyser(It.IsAny<long>(), It.IsAny<AnalyseTyper>()), Times.Once);
        }

        [Fact]
        public async Task GetAnalyseTypeListeTest()
        {
            var result = fugleturAnalyseController.GetAnalyseTypeListe();
            Assert.NotNull(result);
            Assert.IsType<List<AnalyseTypeModel>>(result.ToList());
            Assert.Equal(Enum.GetNames(typeof(AnalyseTyper)).Length, result.ToList().Count);
        }
    }
}
