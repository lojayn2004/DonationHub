using DonationHub.API.Dtos.Auth;
using DonationHub.Application.Features.Auth.Queries.GetMe;
using DonationHub.Application.Features.Auth.Commands.Login;
using DonationHub.Application.Features.Auth.Commands.Logout;
using DonationHub.Application.Features.Auth.Commands.Refresh;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DonationHub.Application.Features.Auth.Commands.Register;
using DonationHub.Application.Common.Dtos;
using DonationHub.Domain.Results.Errors;
using Asp.Versioning;
using DonationHub.API.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHub.API.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController(ISender _mediator) : APIBaseController
    {
        [HttpPost("register")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct)
        {
            var command = new RegisterDonerCommand(dto.Email, dto.Password, dto.FullName, dto.UserName, dto.PreferredLanguage);
            var result = await _mediator.Send(command, ct);
            if(!result.IsSuccess)
                return GetProblemResult(result.Error!);

            if (!string.IsNullOrEmpty(result.Value.RefreshToken))
                SetRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);


            return Ok(result.Value);
        }

        [HttpPost("login")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> Login(LoginDto dto, CancellationToken ct)
        {
            var command = new LoginCommand(dto.Email, dto.Password);
            var result = await _mediator.Send(command, ct);
            if(!result.IsSuccess)
                return GetProblemResult(result.Error!);

           if (!string.IsNullOrEmpty(result.Value.RefreshToken))
                SetRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);
           

            return Ok(result.Value);
        }

        [HttpPost("refresh")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> RefreshToken(CancellationToken ct)
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return GetUnAuthorizedResponse();
            
            var command = new RefreshTokenCommand(refreshToken);
            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);
            if (!string.IsNullOrEmpty(result.Value.RefreshToken))
                SetRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);
            return Ok(result.Value);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                return GetUnAuthorizedResponse();
            var command = new LogoutCommand(refreshToken);
            var result = await _mediator.Send(command, ct);
            if(!result.IsSuccess)
                return GetProblemResult(result.Error!);
            Response.Cookies.Delete("refreshToken");
            return Ok(new { message = "Logged out successfully." });
        }

       
        [Authorize]
        [HttpGet("me")]
        
        public async Task<IActionResult> GetMe(CancellationToken ct)
        {
           
            string userEmail = User.FindFirstValue(ClaimTypes.Email);
           
            if (string.IsNullOrEmpty(userEmail))
                return GetUnAuthorizedResponse();

            var query = new GetProfileQuery(userEmail);
            var result = await _mediator.Send(query, ct);
            if(!result.IsSuccess)
                return GetProblemResult(result.Error!);
            return Ok(result.Value);
        }



        private void SetRefreshTokenCookie(string refreshToken,
            DateTimeOffset expiresAt)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expiresAt.ToUniversalTime(),
                Secure = true,
                SameSite = SameSiteMode.Strict
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }


        private ObjectResult GetUnAuthorizedResponse()
        {
            var problemDetails = new ProblemDetailsDto()
            {
                Title = AuthErrors.InValidCredentials.Message,
                Code = AuthErrors.InValidCredentials.Code,
                TraceId = HttpContext.TraceIdentifier,
                Status = 401,
                Type = $"https://httpstatuses.io/401"

            };
            return new ObjectResult(problemDetails)
            {
                StatusCode = 401,
                ContentTypes = { "application/problem+json" }
            };

        }


    }
}
