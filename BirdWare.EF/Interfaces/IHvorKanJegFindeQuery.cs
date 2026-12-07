using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IHvorKanJegFindeQuery
    {
        Task<IEnumerable<ObsTidligereAar>> GetObsTidligereAar();
    }
}
