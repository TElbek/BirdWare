using BirdWare.Domain.Entities;

namespace BirdWare.EF.Interfaces
{
    public interface IOpdaterFigurKoordinatCommand
    {
        public Task<bool> Opdater(FigurKoordinat figurKoordinat);
    }
}
