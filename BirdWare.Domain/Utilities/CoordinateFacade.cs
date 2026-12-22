using NetTopologySuite.Geometries;

namespace BirdWare.Domain.Utilities
{
    public static class CoordinateFacade
    {
        public static Coordinate CoordinateFactory(double latitude, double longitude)
        {
            //Coordinates in NTS are in terms of X and Y values.
            //To represent longitude and latitude, use X for longitude and Y for latitude.
            //Note that this is backwards from the latitude, longitude format in which you typically see these values.
            //https://learn.microsoft.com/en-us/ef/core/modeling/spatial
            return new Coordinate(longitude, latitude);
        }
    }
}
