using BirdWare.Domain.Entities;
using BirdWare.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BirdWare.Controllers
{
    public class OpdaterFigurKoordinatController(IOpdaterFigurKoordinatCommand opdaterFigurKoordinatCommand)
    {
        [Authorize]
        [HttpPost]
        [Route("api/figurkoordinat/opdater")]
        public async Task<HttpResponseMessage> OpdaterFigurKoordinat([FromBody] FigurKoordinat figurKoordinat)
        {
            return (figurKoordinat.Id > 0 && await opdaterFigurKoordinatCommand.Opdater(figurKoordinat)) ?
                    new HttpResponseMessage(System.Net.HttpStatusCode.OK) :
                    new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest);
        }
    }
}
