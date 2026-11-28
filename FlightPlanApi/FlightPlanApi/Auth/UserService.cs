namespace FlightPlanApi.Auth
{
    /// <summary>
    /// User Service class provides the credentials for this API.
    /// NOTE: DO NOT EVER DO THIS ON A PRODUCTION SYSTEM
    /// IT IS THE WORST SECURITY IMPLEMENTATION
    /// ONLY DONE HERE FOR A REST API DEMO, MINUS PROPER AUTHENTICATION IMPLEMENTATION
    /// IF I COULD GO ABOVE ALL CAPS TO EMPHASIZE THIS, I WOULD
    /// </summary>
    public class UserService : IUserService
    {
        /// <summary>
        /// Authentication task
        /// SEE ALL CAPPED SUMMARY MESSAGE ON CLASS TO REITERATE PRIOR STATEMENT
        /// </summary>
        /// <param name="username">The username to authenticate.</param>
        /// <param name="password">The password to authenticate.</param>
        /// <returns>The authenticated user, or <see langword="null"/> when authentication fails.</returns>
        public Task<User?> Authenticate(string username, string password)
        {
            if (username != "admin" || password != "P@ssw0rd")
            {
                return Task.FromResult<User?>(null);
            }

            var user = new User
            {
                Username = username,
                Id = Guid.NewGuid().ToString("N")
            };

            return Task.FromResult<User?>(user);
        }
    }
}
