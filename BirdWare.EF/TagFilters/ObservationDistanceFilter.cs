using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Geography;

namespace BirdWare.EF.TagFilters
{
    public class ObservationDistanceFilter : ObservationTagFilter
    {
        public override IQueryable<Observation> Filter(List<Tag> tagList, IQueryable<Observation> queryable)
        {
            var distanceTag = tagList
                                .Where(t => t.TagType == TagTypes.Distance)
                                .OrderBy(t => t.SomeValue)
                                .FirstOrDefault() ?? new Tag { SomeValue = 0 };

            var vsopPOI = GeographyFacade.GetPointFromLatLong(GeographyFacade.VSOPLatitude, GeographyFacade.VSOPLongitude);

            return queryable.Where(o => o.Fugletur.Lokalitet.Point != null && 
                   o.Fugletur.Lokalitet.Point.Distance(vsopPOI) <= distanceTag.SomeValue * GeographyFacade.metersPerKilometer);
        }
    }
}
