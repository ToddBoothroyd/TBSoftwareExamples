using FlightPlanApi.Common;
using FlightPlanApi.Models;
using Microsoft.Extensions.Caching.Hybrid;

namespace FlightPlanApi.Data
{
    /// <summary>
    /// Caches flight plan reads and invalidates cached data after successful changes.
    /// </summary>
    public sealed class CachedFlightPlanService(
        DatabaseAdapter databaseAdapter,
        HybridCache cache) : IDatabaseAdapter
    {
        private const string AllFlightPlansCacheKey = "flightplans:all";
        private const string FlightPlanCacheKeyPrefix = "flightplans:id:";

        /// <summary>
        /// Deletes a flight plan and invalidates its cached data.
        /// </summary>
        /// <param name="flightPlanID">The flight plan identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        public async Task<TransactionResult> DeleteFlightPlanById(
            string flightPlanID,
            CancellationToken cancellationToken)
        {
            var result = await databaseAdapter.DeleteFlightPlanById(
                flightPlanID,
                cancellationToken);

            if (result == TransactionResult.Success)
                await InvalidateFlightPlanAsync(flightPlanID);

            return result;
        }

        /// <summary>
        /// Stores a flight plan and invalidates the cached collection.
        /// </summary>
        /// <param name="flightPlan">The flight plan to store.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        public async Task<TransactionResult> FileFlightPlan(
            FlightPlan flightPlan,
            CancellationToken cancellationToken)
        {
            var result = await databaseAdapter.FileFlightPlan(
                flightPlan,
                cancellationToken);

            if (result == TransactionResult.Success)
            {
                await cache.RemoveAsync(
                    AllFlightPlansCacheKey,
                    CancellationToken.None);
            }

            return result;
        }

        /// <summary>
        /// Gets all flight plans, using the cache when available.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>All stored flight plans.</returns>
        public Task<List<FlightPlan>> GetAllFlightPlansAsync(
            CancellationToken cancellationToken)
        {
            return cache.GetOrCreateAsync(
                AllFlightPlansCacheKey,
                async token => await databaseAdapter.GetAllFlightPlansAsync(token),
                cancellationToken: cancellationToken).AsTask();
        }

        /// <summary>
        /// Gets a flight plan by identifier, using the cache when available.
        /// </summary>
        /// <param name="flightPlanID">The flight plan identifier.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>A list containing the matching flight plan, if found.</returns>
        public Task<List<FlightPlan>> GetFlightPlanByIDAsync(
            string flightPlanID,
            CancellationToken cancellationToken)
        {
            return cache.GetOrCreateAsync(
                GetFlightPlanCacheKey(flightPlanID),
                async token => await databaseAdapter.GetFlightPlanByIDAsync(flightPlanID, token),
                cancellationToken: cancellationToken).AsTask();
        }

        /// <summary>
        /// Updates a flight plan and invalidates its cached data.
        /// </summary>
        /// <param name="flightPlanID">The identifier of the flight plan to update.</param>
        /// <param name="flightPlan">The updated flight plan.</param>
        /// <param name="cancellationToken">Token used to cancel the operation.</param>
        /// <returns>The result of the transaction.</returns>
        public async Task<TransactionResult> UpdateFlightPlan(
            string flightPlanID,
            FlightPlan flightPlan,
            CancellationToken cancellationToken)
        {
            var result = await databaseAdapter.UpdateFlightPlan(
                flightPlanID,
                flightPlan,
                cancellationToken);

            if (result == TransactionResult.Success)
                await InvalidateFlightPlanAsync(flightPlanID);

            return result;
        }

        private async Task InvalidateFlightPlanAsync(string flightPlanID)
        {
            await cache.RemoveAsync(AllFlightPlansCacheKey, CancellationToken.None);
            await cache.RemoveAsync(GetFlightPlanCacheKey(flightPlanID), CancellationToken.None);
        }

        private static string GetFlightPlanCacheKey(string flightPlanID)
        {
            return $"{FlightPlanCacheKeyPrefix}{flightPlanID}";
        }
    }
}
