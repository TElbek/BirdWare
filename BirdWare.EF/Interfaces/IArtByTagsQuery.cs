using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IArtByTagsQuery
    {
        Task<IEnumerable<VArt>> GetByTags(IEnumerable<Tag> TagList);
    }
}
