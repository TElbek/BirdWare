using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IAnkomtsDagQuery
    {
        Task<ILookup<long, AnkomstDagBasis>> GetAnkomstData(long familieId);
    }
}
