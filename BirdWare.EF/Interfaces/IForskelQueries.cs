using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IForskelQueries
    {
        Task<IEnumerable<Forskel>> GetForskelIAar();
        Task<IEnumerable<Forskel>> GetForskelSidsteAar();
    }
}
