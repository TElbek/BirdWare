using BirdWare.Domain.Interfaces;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using BirdWare.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BirdWare.Controllers
{
    public class LoginController(ILoginHelper loginHelper, 
                                 ITokenHelper tokenHelper,
                                 IBrugerQuery brugerQuery) : ControllerBase
    {
        [HttpPost]
        [Route("api/auth/login")]
        public IActionResult Login([FromBody] LoginModel loginModel)
        {
            var validator = new LoginValidator();
            if (!validator.Validate(loginModel).IsValid) return BadRequest();

            var isAuthorized = loginHelper.DoLogin(loginModel);
            if (!isAuthorized) return Unauthorized();

            var bruger = brugerQuery.GetBrugerByName(loginModel.Username);
            var token = tokenHelper.GenerateJWTToken(bruger);

            AddHttpOnlyCookie(token);

            return Ok();
        }

        [Authorize]
        [HttpGet]
        [Route("api/auth/me")]
        public IActionResult Me()
        {
            return Ok();
        }

        private void AddHttpOnlyCookie(string token)
        {
            Response?.Cookies.Append("accessToken", token,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddHours(8),
                    Path = "/"
                });
        }
    }
}