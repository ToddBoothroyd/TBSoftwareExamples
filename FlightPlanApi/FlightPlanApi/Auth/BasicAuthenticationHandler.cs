using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using FlightPlanApi.Services;

namespace FlightPlanApi.Auth
{
    /// <summary>
    /// Handles the basic authentication request
    /// </summary>
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IUserService _userService;

        /// <summary>
        /// Constructor to handle basic authentication requests
        /// </summary>
        /// <param name="options">The authentication scheme options.</param>
        /// <param name="logger">The logger factory.</param>
        /// <param name="encoder">The URL encoder.</param>
        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options!, logger!, encoder!)
        {
            _userService = new UserService();
        }

        /// <summary>
        /// Handles the authentication
        /// </summary>
        /// <returns>The authentication result.</returns>
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            User? user;

            try
            {
                var authorizationHeader = Request.Headers.Authorization.ToString();
                if (!AuthenticationHeaderValue.TryParse(authorizationHeader, out var authHeader)
                    || !Validation.ValidateAuthenticationHeader(authHeader))
                {
                    return AuthenticateResult.Fail("Invalid Authorization header.");
                }

                var credentialBytes = Convert.FromBase64String(authHeader.Parameter ?? string.Empty);
                if (!Validation.ValidateCredentialBytes(credentialBytes))
                {
                    return AuthenticateResult.Fail("Invalid Credentials");
                }

                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(new[] { ':' }, 2);
                var username = credentials[0];
                var password = credentials[1];
                user = await _userService.Authenticate(username, password);
            }
            catch
            {
                return AuthenticateResult.Fail("Error Occurred.Authorization failed.");
            }

            if (user == null)
            {
                return AuthenticateResult.Fail("Invalid Credentials");
            }

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id!),
            new Claim(ClaimTypes.Name, user.Username!)
        };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}
