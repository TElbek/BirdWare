using BirdWare.Domain.Utilities;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.Geography
{
    internal static class GeographyFacade
    {
        private const int Srid = 4326;

        public const double VSOPLatitude = 55.8025850215902;
        public const double VSOPLongitude = 12.4654394049127;
        public const double metersPerKilometer = 1000;

        public static Point GetPointFromLatLong(double latitude, double longitude)
        {
            return GetGeometryFactory().CreatePoint(CoordinateFacade.CoordinateFactory(latitude, longitude));
        }

        public static Polygon GetPolygonFromCoordinates(Coordinate[] coordinates)
        {
            return GetGeometryFactory().CreatePolygon(coordinates);
        }       

        private static GeometryFactory GetGeometryFactory()
        {
            return new GeometryFactory(new PrecisionModel(), Srid);
        }
    }
}