namespace FlightPlanApi.Auth
{
    /// <summary>
    /// User member
    /// </summary>
    public class User
    {
        /// <summary>
        /// Identifier for user
        /// </summary>
        public string? Id { get; internal set; }
        /// <summary>
        /// Username for user
        /// </summary>
        public string? Username { get; internal set; }
    }
}
