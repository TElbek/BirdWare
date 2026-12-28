using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Algorithm;

namespace BirdWare.EF.TagFilters
{
    public class FugleturFigurFilter(IPolygonFacade polygonFacade) : FugleturTagFilter
    {
        public override IQueryable<Fugletur> Filter(List<Tag> tagList, IQueryable<Fugletur> queryable)
        {
            var coordinates = polygonFacade.GetCoordinates(tagList[0].Id).Result;
            if (Orientation.IsCCWArea([.. coordinates]))
            {
                var polygon = polygonFacade.GetPolygon(coordinates).Result;
                queryable = queryable.Where(f => f.Lokalitet.Point != null && 
                    (tagList[0].TagType == TagTypes.Figur &&  polygon.Contains(f.Lokalitet.Point) ||
                     tagList[0].TagType == TagTypes.UdenforFigur && !polygon.Contains(f.Lokalitet.Point)));
            }

            return queryable;
        }
    }
}
