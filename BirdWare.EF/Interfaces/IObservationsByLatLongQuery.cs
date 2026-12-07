using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IObservationsByLatLongQuery
    {
        Task<IEnumerable<ByLatitudeLongitude>> GetObservationsByLatLong(List<Tag> tagList);
    }
}
