using BirdWare.Domain.Models;

namespace BirdWare.Interfaces
{
    public interface IHvorKanJegFindeHandler
    {
        Task<IEnumerable<HvorKanJegFindeResponse>> GetHvorKanJegFinde();
    }
}
