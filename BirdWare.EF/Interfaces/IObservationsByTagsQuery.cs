using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IObservationsByTagsQuery
    {
        Task<IEnumerable<VObs>> GetByTags(IEnumerable<Tag> TagList);
    }
}
