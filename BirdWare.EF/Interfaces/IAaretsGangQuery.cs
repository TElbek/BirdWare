using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IAaretsGangQuery
    {
        Task<IEnumerable<AaretsGang>> GetAaretsGang();
    }
}
