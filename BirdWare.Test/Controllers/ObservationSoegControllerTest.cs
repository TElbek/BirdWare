using BirdWare.Controllers;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Moq;
using System.Text.Json;

namespace BirdWare.Test.Controllers
{
    public class ObservationSoegControllerTest
    {
        private readonly Mock<IObservationsByTagsQuery> observationsByTagsQueryMock = new();
        private readonly ObservationSoegController observationSoegController;

        public ObservationSoegControllerTest()
        {
            observationsByTagsQueryMock.Setup(o => o.GetByTags(It.IsAny<List<Tag>>())).Returns(Task.FromResult<Tag[]>);
            observationSoegController = new ObservationSoegController(observationsByTagsQueryMock.Object);
        }

        [Fact]
        public void GetObservationsByTagsTest()
        {
            var tagList = new List<Tag>() { new() { Id = 1, Name = "Tag1", TagType = TagTypes.Art } };
            var tagListAsJson = JsonSerializer.Serialize(tagList);
            observationSoegController.GetObservationsByTags(tagListAsJson);
            observationsByTagsQueryMock.Verify(o => o.GetByTags(It.IsAny<List<Tag>>()), Times.Once);
        }
    }
}
