using FlightPlanApi.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;

namespace FlightPlanApi.Services
{
    /// <summary>
    /// Validation class performs all checks
    /// </summary>
    public static class Validation
    {
        /// <summary>
        /// Validates the cancellation token to ensure it has not been bypassed for cancellation (as an attack vector on denial of service) or that it has not had cancellation request already 
        /// </summary>
        /// <param name="token">CancellationToken</param>
        /// <returns>Boolean</returns>
        public static bool ValidateCancellationToken(CancellationToken token)
        {
            return !token.IsCancellationRequested;
        }

        /// <summary>
        /// Validates a Basic Authentication header.
        /// </summary>
        /// <param name="authHeader">Parsed authentication header</param>
        /// <returns>Boolean</returns>
        public static bool ValidateAuthenticationHeader(AuthenticationHeaderValue? authHeader)
        {
            return authHeader is not null
                && authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(authHeader.Parameter);
        }

        /// <summary>
        /// Validates the decoded Basic Authentication credential bytes.
        /// </summary>
        /// <param name="credentialBytes">Decoded credential bytes</param>
        /// <returns>Boolean</returns>
        public static bool ValidateCredentialBytes(byte[]? credentialBytes)
        {
            if (credentialBytes is null || credentialBytes.Length == 0)
                return false;

            try
            {
                var credentials = new UTF8Encoding(false, true).GetString(credentialBytes);
                return ValidateCredentials(credentials);
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
        }

        /// <summary>
        /// Validates the decoded Basic Authentication credential string.
        /// </summary>
        /// <param name="credentials">Decoded credentials in username:password format</param>
        /// <returns>Boolean</returns>
        public static bool ValidateCredentials(string? credentials)
        {
            if (string.IsNullOrEmpty(credentials))
                return false;

            var credentialParts = credentials.Split(new[] { ':' }, 2);
            return credentialParts.Length == 2
                && ValidateUsername(credentialParts[0])
                && ValidatePassword(credentialParts[1]);
        }

        /// <summary>
        /// Validates a Basic Authentication username.
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns>Boolean</returns>
        public static bool ValidateUsername(string? username)
        {
            return !string.IsNullOrWhiteSpace(username);
        }

        /// <summary>
        /// Validates a Basic Authentication password.
        /// </summary>
        /// <param name="password">Password</param>
        /// <returns>Boolean</returns>
        public static bool ValidatePassword(string? password)
        {
            return !string.IsNullOrWhiteSpace(password);
        }

        /// <summary>
        /// Validates a Flight Plan
        /// </summary>
        /// <param name="flightPlan">FlightPlan</param>
        /// <returns>Boolean</returns>
        public static bool ValidateFlightPlan(FlightPlan flightPlan)
        {
            if (flightPlan is null
                || !ValidateFlightPlanId(flightPlan.FlightPlanId))
            {
                return false;
            }

            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(
                    flightPlan,
                    new ValidationContext(flightPlan),
                    validationResults,
                    validateAllProperties: true))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(flightPlan.AircraftIdentification)
                || string.IsNullOrWhiteSpace(flightPlan.AircraftType)
                || string.IsNullOrWhiteSpace(flightPlan.DepartureAirport)
                || string.IsNullOrWhiteSpace(flightPlan.ArrivalAirport)
                || string.IsNullOrWhiteSpace(flightPlan.Route))
            {
                return false;
            }

            return flightPlan.DepartureTime != default
                && flightPlan.ArrivalTime != default
                && flightPlan.ArrivalTime > flightPlan.DepartureTime;
        }

        /// <summary>
        /// Validates a Flight Plan ID
        /// </summary>
        /// <param name="flightPlanId">string</param>
        /// <returns>Boolean</returns>
        public static bool ValidateFlightPlanId(string flightPlanId)
        {
            //Valid example: 13a2f624684e4c98aac25963596d542b

            if (string.IsNullOrWhiteSpace(flightPlanId))
                return false;

            string pattern = "^(?=.*[a-z])(?=.*[0-9])[a-z0-9]{32}\\z";
            Regex validate = new(pattern);

            return validate.IsMatch(flightPlanId);
        }
    }
}
