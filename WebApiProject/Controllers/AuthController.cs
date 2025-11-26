using Google.Apis.Auth;
using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.EmailService;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using WebApiProject.Services.ServicesAuth;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;


namespace WebApiProject.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly IEmailService _emailService;

        public AuthController(IAuthServices authServices, IHostingEnvironment hosting, IOptions<AppSettings> options, IUserServices userServices, IEmailService emailService)
        {
            _authServices = authServices;
            _hosting = hosting;
            _userServices = userServices;
            _emailService = emailService;
            _settings = options.Value;
        }

        public IHostingEnvironment _hosting { get; }
        public IUserServices _userServices { get; }
        public IAuthServices _authServices { get; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm]DtoCreateNewUser model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reuslt = await _authServices.RegisterAsync(model, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFile),false);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            var token = await SendEmailConfirmationTokenAsync(reuslt.Data);

            return Ok(token);
        }

        [HttpPost("register-not-chacke-email")]
        public async Task<IActionResult> RegisterAdmin([FromForm] DtoCreateNewUser model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reuslt = await _authServices.RegisterAsync(model, Path.Combine(_hosting.WebRootPath, _settings.Paths.UpLoadFile), true);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);


            return Ok(reuslt.Data);
        }


        [HttpPost("login")]
        public async Task<IActionResult> GetToken([FromBody]DtoCreateNewToken model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            DtoAuthModel reuslt = await _authServices.CreateNewTokenAsync(model);

            if (!reuslt.IsAuth)
                return BadRequest(reuslt.Message);

            if (!string.IsNullOrEmpty(reuslt.RefreshToken))
                SetRefreshTokenCookie(reuslt.RefreshToken, reuslt.RefreshTokenExpireOn);


            return Ok(reuslt);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody]string refreshToken)
        {

            var result = await _authServices.RefreshTokenAsync(refreshToken);
            if (!result.IsAuth)
            {
                return BadRequest(result.Message);
            }

            SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpireOn);


            return Ok(result);
        }


        [HttpPost("refresh-token-cookie")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            var result = await _authServices.RefreshTokenAsync(refreshToken);
            if (!result.IsAuth)
            {
                return BadRequest(result.Message);
            }

            SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpireOn);


            return Ok(result);
        }

        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeToken([FromBody]string Token)
        {
            var result = await _authServices.RevokeTokenAsync(Token);
            if (result)
                return Ok("revoke successfully.");
            return BadRequest("error form Token");

        }
        [HttpPost("revoke-token-cookie")]
        public async Task<IActionResult> RevokeTokenByCookie()
        {
            string? Token = Request.Cookies["refreshToken"];
            if(string.IsNullOrEmpty(Token))
                return BadRequest("error form Token");

            var result = await _authServices.RevokeTokenAsync(Token);
            if (result)
                return Ok("revoke successfully.");

            return BadRequest("error form Token");

        }


        private void SetRefreshTokenCookie(string refreshToken, DateTime expires)
        {

            var cookOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expires.ToLocalTime(),
                Secure=true,
                SameSite = SameSiteMode.None,

            };
            Response.Cookies.Append("refreshToken", refreshToken, cookOptions);


        }


        private async Task<string> SendEmailConfirmationTokenAsync(ResultDataCreateUser model)
        {
            var logoUrl = $"{Request.Scheme}://{Request.Host}/logo.png";

            var verificationLink = Url.Action("ConfirmEmail", "Auth",
                new { userId = model.Id, token = model.token }, Request.Scheme);


            var body = await EmailTemplateHelper.GetTemplateAsync("EmailTemplate", new Dictionary<string, string>
         {
        { "UserName", model.UserName },
        { "VerificationLink", verificationLink },
              
        { "LogoUrl", logoUrl }
         });

            var dto = new CustomEmailRequestDto
            {
                ToEmail = model.Email,
                Subject = "تأكيد الحساب - منصة أثراء",
                Body = body
            };

            await _emailService.SendEmailAsync(dto);
            return verificationLink;
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            string resultMessage = await _authServices.ProcessingConfirmEmail(userId, token);

            if (!string.IsNullOrEmpty(resultMessage))
                return Content(resultMessage);

            return Redirect(_settings.LoginPage);

        }

        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequestDto request)
        {
            if (string.IsNullOrEmpty(request.Token))
                return BadRequest("Token is required");

            try
            {
                // تحقق من التوكين عند Google
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.Token);

                // هنا نأخذ الاسم الأول والآخر والبريد فقط
                var response = new GoogleLoginModelDto
                {
                    FirstName = payload.GivenName,
                    LastName = payload.FamilyName,
                    Email = payload.Email,
                    Subject=payload.Subject,
                };

                DtoAuthModel reuslt = await _authServices.ProcessingLoginOrRegisterBYGoogleAsync(response);

                if (!reuslt.IsAuth)
                    return BadRequest(reuslt.Message);

                if (!string.IsNullOrEmpty(reuslt.RefreshToken))
                    SetRefreshTokenCookie(reuslt.RefreshToken, reuslt.RefreshTokenExpireOn);


                return Ok(reuslt);

                
            }
            catch (Google.Apis.Auth.InvalidJwtException ex)
            {
                return BadRequest($"Invalid token: {ex.Message}");
            }
        }


    }
}
