using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IForeslaaArterPaaTurQuery
    {
        Task<IEnumerable<ArtForslag>> ForeslaaArterSenesteTur();
    }
}
