namespace FlightPlanApi.Common
{
    /// <summary>
    /// Transaction state enumeration
    /// </summary>
    public enum TransactionResult
    {
        /// <summary>
        /// Request is malformed, often due to failing validation
        /// </summary>
        BadRequest,
        /// <summary>
        /// Request is successful
        /// </summary>
        Success,
        /// <summary>
        /// Request failed, often due to inability to process particular request but possibly server error
        /// </summary>
        Failure,
        /// <summary>
        /// Requested resource(s) could not be found
        /// </summary>
        NotFound,
        /// <summary>
        /// Request failed due to server error
        /// </summary>
        ServerError
    }
}
