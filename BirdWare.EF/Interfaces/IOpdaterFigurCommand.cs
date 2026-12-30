using BirdWare.Domain.Entities;

namespace BirdWare.EF.Interfaces
{
    public interface IOpdaterFigurCommand
    {
        public Task<bool> Opdater(BirdWareContext birdWareContext, Figur figur, IEnumerable<FigurKoordinat> figurKoordinater);
    }
}
