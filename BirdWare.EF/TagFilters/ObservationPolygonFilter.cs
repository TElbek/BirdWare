using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.Domain.Utilities;
using BirdWare.EF.Geography;
using NetTopologySuite.Geometries;

namespace BirdWare.EF.TagFilters
{
    public class ObservationPolygonFilter() : ObservationTagFilter
    {
        private static Coordinate Helsingoer() => CoordinateFacade.CoordinateFactory(56.03930321, 12.62033409);
        private static Coordinate Gilbjerghoved() => CoordinateFacade.CoordinateFactory(56.126419, 12.270781);
        private static Coordinate Spodsbjerg() => CoordinateFacade.CoordinateFactory(55.978411, 11.861495);
        private static Coordinate Roskilde() => CoordinateFacade.CoordinateFactory(55.65702138, 12.05752432);
        private static Coordinate Vestamager() => CoordinateFacade.CoordinateFactory(55.582617, 12.541112);

        public override IQueryable<Observation> Filter(List<Tag> tagList, IQueryable<Observation> queryable)
        {
            var coordinates = new Coordinate[]
            {
                GeographyFacade.Move(Helsingoer(), 90, 5),
                GeographyFacade.Move(Gilbjerghoved(), 0, 5),
                GeographyFacade.Move(Spodsbjerg(), 270, 5),
                GeographyFacade.Move(Roskilde(), 180, 5),
                GeographyFacade.Move(Vestamager(), 180, 5),
                GeographyFacade.Move(Helsingoer(), 90, 5)
            };

            var polygon = GeographyFacade.GetPolygonFromCoordinates(coordinates);

            return queryable.Where(o => o.Fugletur.Lokalitet.Point != null && 
                                          polygon.Contains(o.Fugletur.Lokalitet.Point));
        }
    }
}
