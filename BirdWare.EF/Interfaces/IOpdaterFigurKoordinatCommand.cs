using BirdWare.Domain.Entities;

namespace BirdWare.EF.Interfaces
{
    public interface IOpdaterFigurKoordinatCommand
    {
        public bool Opdater(FigurKoordinat figurKoordinat);
    }
}
