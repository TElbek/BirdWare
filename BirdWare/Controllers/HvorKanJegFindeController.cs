using BirdWare.Domain.Models;
using BirdWare.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BirdWare.Controllers
{
    [ApiController]
    public class HvorKanJegFindeController(IHvorKanJegFindeHandler hvorKanJegFindeHandler) : ControllerBase
    {
        [HttpGet]
        [Route("api/hvorkanjegfinde")]
        public async Task<IEnumerable<HvorKanJegFindeResponse>> HvorKanJegFinde()
        {
            return await hvorKanJegFindeHandler.GetHvorKanJegFinde();
        }
    }
}
