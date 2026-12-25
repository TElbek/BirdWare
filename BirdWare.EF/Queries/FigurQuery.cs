using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirdWare.EF.Queries
{
    public class FigurQuery(BirdWareContext birdWareContext) : IFigurQuery
    {
        public async Task<IEnumerable<FigurKoordinat>> GetFigurKoordinater(long figurId)
        {
            var koordinater = await birdWareContext.FigurKoordinat
                        .Where(q => q.FigurId == figurId)
                        .ToListAsync();

            double centerX = koordinater.Average(p => p.Longitude);
            double centerY = koordinater.Average(p => p.Latitude);

            return [.. koordinater];
        }
    }
}
