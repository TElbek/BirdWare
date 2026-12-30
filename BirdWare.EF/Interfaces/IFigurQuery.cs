using BirdWare.Domain.Entities;

namespace BirdWare.EF.Interfaces
{
    public interface IFigurQuery
    {
        Task<IEnumerable<FigurKoordinat>> GetFigurKoordinater(long figurId);
        Task<Figur?> GetFigur(long figurId);
    }
}
