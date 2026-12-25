using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;

namespace BirdWare.EF.Commands
{
    public class OpdaterFigurKoordinatCommand(BirdWareContext birdWareContext) : ContextBase(birdWareContext), IOpdaterFigurKoordinatCommand
    {
        public bool Opdater(FigurKoordinat figurKoordinat)
        {
            var toBeUpdated = birdWareContext.FigurKoordinat.FirstOrDefault(q => q.Id == figurKoordinat.Id);
            if (toBeUpdated != null)
            {
                var otherToBeUpdated = birdWareContext.FigurKoordinat.FirstOrDefault(
                             q => q.FigurId == toBeUpdated.FigurId &&
                                  q.Id != toBeUpdated.Id &&
                                  q.Latitude == toBeUpdated.Latitude &&
                                  q.Longitude == toBeUpdated.Longitude);

                if (otherToBeUpdated != null)
                {
                    otherToBeUpdated.Latitude = figurKoordinat.Latitude;
                    otherToBeUpdated.Longitude = figurKoordinat.Longitude;
                }

                toBeUpdated.Latitude = figurKoordinat.Latitude;
                toBeUpdated.Longitude = figurKoordinat.Longitude;

                birdWareContext.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
