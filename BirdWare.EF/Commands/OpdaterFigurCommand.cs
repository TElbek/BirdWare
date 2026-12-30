using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;

namespace BirdWare.EF.Commands
{
    public class OpdaterFigurCommand(IPolygonFacade polygonFacade) : IOpdaterFigurCommand
    {
        public async Task<bool> Opdater(BirdWareContext birdWareContext, Figur figur, IEnumerable<FigurKoordinat> figurKoordinater)
        {
            if (birdWareContext.Figur.Any(q => q.Id == figur.Id) &&
                birdWareContext.FigurKoordinat.Any(q => q.FigurId == figur.Id))
            {
                var toBeUpdated = birdWareContext.Figur.FirstOrDefault(q => q.Id == figur.Id);

                if (toBeUpdated != null)
                {
                    var coordinates = await polygonFacade.GetCoordinates(figurKoordinater);
                    toBeUpdated.Polygon = await polygonFacade.GetPolygon(coordinates);
                    return true;
                }
            }

            return false;
        }
    }
}
