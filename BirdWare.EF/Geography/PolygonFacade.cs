using BirdWare.Domain.Utilities;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.Geography
{
    public class PolygonFacade(BirdWareContext birdWareContext) : IPolygonFacade
    {
        public Polygon GetPolygon(long polygonId)
        {
            var coordinates = new List<Coordinate>();

            var polygonKoordinater = birdWareContext.PolygonKoordinat.Where(q => q.PolygonId == polygonId);
            foreach (var koordinat in polygonKoordinater)
            {
                coordinates.Add(CoordinateFacade.CoordinateFactory(koordinat.Latitude, koordinat.Longitude));
            }

            return GeographyFacade.GetPolygonFromCoordinates([.. coordinates]);
        }
    }
}
