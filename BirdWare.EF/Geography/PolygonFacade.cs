using BirdWare.Domain.Entities;
using BirdWare.Domain.Utilities;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.Geography
{
    public class PolygonFacade(IFigurQuery figurQuery) : IPolygonFacade
    {
        public async Task<IEnumerable<Coordinate>> GetCoordinates(long figurId)
        {            
            var figurKoordinater = await figurQuery.GetFigurKoordinater(figurId);
            return CoordinateListFactory(figurKoordinater);
        }

        public async Task<IEnumerable<Coordinate>> GetCoordinates(IEnumerable<FigurKoordinat> figurKoordinater)
        {
            return CoordinateListFactory(figurKoordinater);
        }

        private static List<Coordinate> CoordinateListFactory(IEnumerable<FigurKoordinat> figurKoordinater)
        {
            var coordinates = new List<Coordinate>();
            foreach (var koordinat in figurKoordinater)
            {
                coordinates.Add(CoordinateFacade.CoordinateFactory(koordinat.Latitude, koordinat.Longitude));
            }
            return coordinates;
        }

        public async Task<Polygon> GetPolygon(IEnumerable<Coordinate> coordinates) => 
            GeographyFacade.GetPolygonFromCoordinates([.. coordinates]);
    }
}
