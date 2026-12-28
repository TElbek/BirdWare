using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BirdWare.Controllers
{
    [Authorize]
    public class FigurController(IFigurQuery figurQuery) : ControllerBase
    {
        [HttpGet]
        [Route("api/figur/{id}")]
        public async Task<IEnumerable<FigurKoordinat>> GetFigurKoordinater(long id)
        {
            return await figurQuery.GetFigurKoordinater(id);
        }
    }
}
