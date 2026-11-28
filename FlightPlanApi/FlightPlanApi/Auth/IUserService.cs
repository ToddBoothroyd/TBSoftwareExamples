namespace FlightPlanApi.Auth
{
    /// <summary>
    /// User service interface contract
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Authenticates username/password
        /// </summary>
        /// <param name="username">The username to authenticate.</param>
        /// <param name="password">The password to authenticate.</param>
        /// <returns>The authenticated user, or <see langword="null"/> when authentication fails.</returns>
        Task<User?> Authenticate(string username, string password);
    }
}
