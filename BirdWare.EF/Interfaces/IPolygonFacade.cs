using NetTopologySuite.Geometries;

namespace BirdWare.EF.Interfaces
{
    public interface IPolygonFacade
    {
        Task<Polygon> GetPolygon(long polygonId);
    }
}
