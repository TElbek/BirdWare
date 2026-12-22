using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;

namespace BirdWare.EF.TagFilters
{
    public class ObservationFigurFilter(IPolygonFacade polygonFacade) : ObservationTagFilter
    {
        public override IQueryable<Observation> Filter(List<Tag> tagList, IQueryable<Observation> queryable)
        {
            var polygon = polygonFacade.GetPolygon(tagList[0].Id).Result;
            return queryable.Where(o => o.Fugletur.Lokalitet.Point != null && 
                                          polygon.Contains(o.Fugletur.Lokalitet.Point));
        }
    }
}
