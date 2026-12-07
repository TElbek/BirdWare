using BirdWare.Domain.Models;

namespace BirdWare.Business
{
    public interface IAnkomtsDagHandler
    {
        Task<IEnumerable<AnkomstDag>> Handle(long familieId);
    }
}
