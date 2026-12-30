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

            return [.. koordinater];
        }

        public async Task<Figur?> GetFigur(long figurId)
        {
            return await birdWareContext.Figur.FirstOrDefaultAsync(q => q.Id == figurId);
        }
    }
}
