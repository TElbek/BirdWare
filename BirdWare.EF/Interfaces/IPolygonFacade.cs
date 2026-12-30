using BirdWare.Domain.Entities;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.Interfaces
{
    public interface IPolygonFacade
    {
        Task<Polygon> GetPolygon(IEnumerable<Coordinate> coordinates);
        Task<IEnumerable<Coordinate>> GetCoordinates(long figurId);
        Task<IEnumerable<Coordinate>> GetCoordinates(IEnumerable<FigurKoordinat> figurKoordinater);
    }
}
