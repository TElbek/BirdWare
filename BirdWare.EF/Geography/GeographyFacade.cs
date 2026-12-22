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
            return GetGeometryFactory().CreatePoint(CoordinateFactory(latitude, longitude));
        }

        public static Polygon GetPolygonFromCoordinates(Coordinate[] coordinates)
        {
            return GetGeometryFactory().CreatePolygon(coordinates);
        }

        public static Coordinate CoordinateFactory(double latitude, double longitude)
        {
            //Coordinates in NTS are in terms of X and Y values.
            //To represent longitude and latitude, use X for longitude and Y for latitude.
            //Note that this is backwards from the latitude, longitude format in which you typically see these values.
            //https://learn.microsoft.com/en-us/ef/core/modeling/spatial
            return new Coordinate(longitude, latitude);
        }

        public static Coordinate Move(Coordinate origin, double bearingDegrees, double distanceKm)
        {
            const double earthRadiusKm = 6371.0088;
            static double ToRadians(double degrees) => degrees * Math.PI / 180;
            static double ToDegrees(double radians) => radians * 180 / Math.PI;

            double lat1 = ToRadians(origin.Y);
            double lon1 = ToRadians(origin.X);
            double bearing = ToRadians(bearingDegrees);
            double angularDistance = distanceKm / earthRadiusKm;

            double lat2 = Math.Asin(
                Math.Sin(lat1) * Math.Cos(angularDistance) +
                Math.Cos(lat1) * Math.Sin(angularDistance) * Math.Cos(bearing));

            double lon2 = lon1 + Math.Atan2(
                Math.Sin(bearing) * Math.Sin(angularDistance) * Math.Cos(lat1),
                Math.Cos(angularDistance) - Math.Sin(lat1) * Math.Sin(lat2));

            double longitude = (ToDegrees(lon2) + 540) % 360 - 180;
            return new Coordinate(longitude, ToDegrees(lat2));
        }

        private static GeometryFactory GetGeometryFactory()
        {
            return new GeometryFactory(new PrecisionModel(), Srid);
        }
    }
}