using NetTopologySuite.Geometries;

namespace BirdWare.EF.Interfaces
{
    public interface IPolygonFacade
    {
        Polygon GetPolygon(long polygonId);
    }
}
