using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface ITagQuery
    {
        IEnumerable<Tag> GetTagListObservation();
        IEnumerable<Tag> GetTagListFugletur();
        IEnumerable<Tag> GetTagListSpecies();
    }
}
