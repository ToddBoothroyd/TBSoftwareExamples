using FlightPlanApi.Common;
using FlightPlanApi.Models;

namespace FlightPlanApi.Data
{
    /// <summary>Defines validated flight plan data operations.</summary>
    public interface IDatabaseAdapter
    {
        /// <summary>Deletes a flight plan by identifier.</summary>
        /// <param name="flightPlanID">The flight plan identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        Task<TransactionResult> DeleteFlightPlanById(string flightPlanID, CancellationToken cancellationToken);
        
        /// <summary>Stores a flight plan.</summary>
        /// <param name="flightPlan">The flight plan to store.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        Task<TransactionResult> FileFlightPlan(FlightPlan flightPlan, CancellationToken cancellationToken);
        
        /// <summary>Gets all flight plans.</summary>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The flight plans.</returns>
        Task<List<FlightPlan>> GetAllFlightPlansAsync(CancellationToken cancellationToken);
        
        /// <summary>Gets a flight plan by identifier.</summary>
        /// <param name="flightPlanID">The flight plan identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>A list containing the matching flight plan, if found.</returns>
        Task<List<FlightPlan>> GetFlightPlanByIDAsync(string flightPlanID, CancellationToken cancellationToken);
        
        /// <summary>Updates a flight plan.</summary>
        /// <param name="flightPlanID">The identifier of the flight plan to update.</param>
        /// <param name="flightPlan">The updated flight plan.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        Task<TransactionResult> UpdateFlightPlan(string flightPlanID, FlightPlan flightPlan, CancellationToken cancellationToken);
        

    }
}
