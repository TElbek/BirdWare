using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IFugleturObservationQuery
    {
        Task<IEnumerable<VObs>> GetObservationer(long FugleturId);
    }
}
