using FlightPlanApi.Common;
using FlightPlanApi.Models;

namespace FlightPlanApi.Data
{
    /// <summary>Defines storage operations for flight plans.</summary>
    public interface IDatabase
    {
        /// <summary>Gets all stored flight plans.</summary>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The stored flight plans</returns>
        Task<IReadOnlyList<FlightPlan>> GetCollection(CancellationToken cancellationToken);
        
        /// <summary>Deletes a flight plan by identifier.</summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        Task<TransactionResult> DeleteFlightPlanById(string flightPlanId, CancellationToken cancellationToken);
        
        /// <summary>Stores a flight plan.</summary>
        /// <param name="flightPlan">The flight plan to store</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        Task<TransactionResult> FileFlightPlan(FlightPlan flightPlan, CancellationToken cancellationToken);
        
        /// <summary>Updates a stored flight plan.</summary>
        /// <param name="flightPlanId">The identifier of the flight plan to update</param>
        /// <param name="flightPlan">The updated flight plan</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        Task<TransactionResult> UpdateFlightPlan(string flightPlanId, FlightPlan flightPlan, CancellationToken cancellationToken);
    }
}
