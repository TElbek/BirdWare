using NetTopologySuite.Geometries;

namespace BirdWare.EF.Interfaces
{
    public interface IPolygonFacade
    {
        Task<Polygon> GetPolygon(IEnumerable<Coordinate> coordinates);
        Task<IEnumerable<Coordinate>> GetCoordinates(long figurId);
    }
}
