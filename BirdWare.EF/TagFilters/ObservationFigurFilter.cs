using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using NetTopologySuite.Algorithm;

namespace BirdWare.EF.TagFilters
{
    public class ObservationFigurFilter(IPolygonFacade polygonFacade, IFigurQuery figurQuery) : ObservationTagFilter
    {
        public override IQueryable<Observation> Filter(List<Tag> tagList, IQueryable<Observation> queryable)
        {
            var coordinates = polygonFacade.GetCoordinates(tagList[0].Id).Result;
            if (!Orientation.IsCCW([.. coordinates])) return queryable;

            try
            {
                var figur = figurQuery.GetFigur(tagList[0].Id).Result;

                queryable = queryable.Where(o => o.Fugletur.Lokalitet.Point != null &&
                   (tagList[0].TagType == TagTypes.Figur ? (figur != null && figur.Polygon != null && figur.Polygon.Contains(o.Fugletur.Lokalitet.Point)) :
                   (tagList[0].TagType == TagTypes.UdenforFigur && figur != null && figur.Polygon != null && !figur.Polygon.Contains(o.Fugletur.Lokalitet.Point))));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return queryable;
            }

            return queryable;
        }
    }
}
