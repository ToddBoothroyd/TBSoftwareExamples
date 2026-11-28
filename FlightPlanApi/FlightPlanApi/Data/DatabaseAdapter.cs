using FlightPlanApi.Common;
using FlightPlanApi.Models;
using FlightPlanApi.Services;
using Microsoft.Extensions.Caching.Hybrid;

namespace FlightPlanApi.Data
{
    /// <summary>
    /// Concrete implementation of database calls
    /// </summary>
    public sealed class DatabaseAdapter(IDatabase database) : IDatabaseAdapter
    {
        private readonly IDatabase _database = database;

        /// <summary>
        /// Deletes a resource
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        public async Task<TransactionResult> DeleteFlightPlanById(string flightPlanId, CancellationToken cancellationToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return TransactionResult.BadRequest;

            cancellationToken.ThrowIfCancellationRequested();

            return await _database.DeleteFlightPlanById(flightPlanId, cancellationToken);
        }

        /// <summary>
        /// Files a resource
        /// </summary>
        /// <param name="flightPlan">The flight plan to store</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        public async Task<TransactionResult> FileFlightPlan(FlightPlan flightPlan, CancellationToken cancellationToken)
        {
            if (!Validation.ValidateFlightPlan(flightPlan))
                return TransactionResult.BadRequest;

            cancellationToken.ThrowIfCancellationRequested();

            var flightPlans = await _database.FileFlightPlan(flightPlan, cancellationToken);

            return flightPlans;
        }

        /// <summary>
        /// Returns a resource by identifier
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>A list containing the matching flight plan, if found</returns>
        /// <exception cref="InvalidDataException"></exception>
        public async Task<List<FlightPlan>> GetFlightPlanByIDAsync(string flightPlanId, CancellationToken cancellationToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                throw new InvalidDataException("Flight Plan Id is invalid");
            cancellationToken.ThrowIfCancellationRequested();

            var flightPlans = await _database.GetCollection(cancellationToken);

            return flightPlans.FirstOrDefault(fp => fp.FlightPlanId == flightPlanId) is { } flightPlan
                ? [flightPlan]
                : [];
        }

        /// <summary>
        /// Gets all resources
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>All stored flight plans</returns>
        /// <exception cref="InvalidDataException"></exception>
        public async Task<List<FlightPlan>> GetAllFlightPlansAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

                return [.. await _database.GetCollection(cancellationToken)];
        }

        /// <summary>
        /// Updates a resource
        /// </summary>
        /// <param name="flightPlanId">The identifier of the flight plan to update</param>
        /// <param name="flightPlan">The updated flight plan</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        /// <exception cref="InvalidDataException"></exception>
        public Task<TransactionResult> UpdateFlightPlan(string flightPlanId, FlightPlan flightPlan, CancellationToken cancellationToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                throw new InvalidDataException("Flight Plan Id is invalid");

            if (!Validation.ValidateFlightPlan(flightPlan))
                throw new InvalidDataException("Flight Plan is invalid");

            cancellationToken.ThrowIfCancellationRequested();

            return _database.UpdateFlightPlan(flightPlanId, flightPlan, cancellationToken);
        }
    }
}
