using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IFugletureByTagsQuery
    {
        Task<IEnumerable<VTur>> GetFugletureByTags(IEnumerable<Tag> TagList);
    }
}
