using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Algorithm;

namespace BirdWare.EF.TagFilters
{
    public class ObservationFigurFilter(IPolygonFacade polygonFacade) : ObservationTagFilter
    {
        public override IQueryable<Observation> Filter(List<Tag> tagList, IQueryable<Observation> queryable)
        {
            var coordinates = polygonFacade.GetCoordinates(tagList[0].Id).Result;
            if (Orientation.IsCCW([.. coordinates]))
            {
                try
                {
                    var polygon = polygonFacade.GetPolygon(coordinates).Result;

                    queryable = queryable.Where(o => o.Fugletur.Lokalitet.Point != null &&
                               (tagList[0].TagType == TagTypes.Figur &&  polygon.Contains(o.Fugletur.Lokalitet.Point) || 
                                tagList[0].TagType == TagTypes.UdenforFigur && !polygon.Contains(o.Fugletur.Lokalitet.Point)));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return queryable;
                }
            }

            return queryable;
        }
    }
}
