using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;

namespace BirdWare.EF.Commands
{
    public class OpdaterFigurKoordinatCommand(BirdWareContext birdWareContext, IOpdaterFigurCommand opdaterFigurCommand) : ContextBase(birdWareContext), IOpdaterFigurKoordinatCommand
    {
        public async Task<bool> Opdater(FigurKoordinat figurKoordinat)
        {
            var toBeUpdated = birdWareContext.FigurKoordinat.FirstOrDefault(q => q.Id == figurKoordinat.Id);
            if (toBeUpdated != null)
            {
                birdWareContext.Database.BeginTransaction();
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

                var koordinaterForFigur = birdWareContext.FigurKoordinat.Where(q => q.FigurId == figurKoordinat.FigurId);
                await opdaterFigurCommand.Opdater(birdWareContext, new Figur { Id = figurKoordinat.FigurId }, koordinaterForFigur);

                await birdWareContext.SaveChangesAsync();
                await birdWareContext.Database.CommitTransactionAsync();
                return true;
            }

            return false;
        }
    }
}
