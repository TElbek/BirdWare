using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;

namespace BirdWare.EF.TagFilters
{
    public class FugleturPolygonFilter(IPolygonFacade polygonFacade) : FugleturTagFilter
    {
        public override IQueryable<Fugletur> Filter(List<Tag> tagList, IQueryable<Fugletur> queryable)
        {

            var polygon = polygonFacade.GetPolygon(tagList[0].Id);
            return queryable.Where(f => f.Lokalitet.Point != null &&
                                          polygon.Contains(f.Lokalitet.Point));
        }
    }
}
