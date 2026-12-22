using BirdWare.Domain.Utilities;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.Geography
{
    public class PolygonFacade(IFigurQuery figurQuery) : IPolygonFacade
    {
        public async Task<Polygon> GetPolygon(long figurId)
        {
            var coordinates = new List<Coordinate>();

            var figurKoordinater = await figurQuery.GetFigurKoordinater(figurId);
            foreach (var koordinat in figurKoordinater)
            {
                coordinates.Add(CoordinateFacade.CoordinateFactory(koordinat.Latitude, koordinat.Longitude));
            }

            return GeographyFacade.GetPolygonFromCoordinates([.. coordinates]);
        }
    }
}
