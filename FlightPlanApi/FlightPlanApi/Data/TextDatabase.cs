using FlightPlanApi.Common;
using FlightPlanApi.Models;
using FlightPlanApi.Services;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlightPlanApi.Data
{
    /// <summary>Stores flight plans in a JSON file</summary>
    public sealed class TextDatabase : IDatabase
    {
        private readonly string flightPlanFile = "FlightPlans.json";
        private readonly string flightPlanFilePath = string.Empty;
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private readonly SemaphoreSlim fileLock = new(1, 1);
        private readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            MaxDepth = 32,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };

        /// <summary>Initializes the JSON file database.</summary>
        public TextDatabase()
        {
            flightPlanFilePath = Path.Combine(AppContext.BaseDirectory, "Data", flightPlanFile);
        }


        /// <summary>Deletes a flight plan by identifier.</summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction.</returns>
        public async Task<TransactionResult> DeleteFlightPlanById(
            string flightPlanId,
            CancellationToken cancellationToken = default)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return TransactionResult.BadRequest;

            cancellationToken.ThrowIfCancellationRequested();

            await fileLock.WaitAsync(cancellationToken);

            try
            {
                List<FlightPlan> flightPlans =
                    [.. await GetCollection(cancellationToken)];

                int removed = flightPlans.RemoveAll(
                    flightPlan => flightPlan.FlightPlanId == flightPlanId);

                if (removed == 0)
                    return TransactionResult.NotFound;

                await WriteCollection(flightPlans, cancellationToken);
                return TransactionResult.Success;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                return TransactionResult.ServerError;
            }
            finally
            {
                fileLock.Release();
            }
        }

        /// <summary>Reads and validates all flight plans from storage.</summary>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The stored flight plans.</returns>
        public async Task<IReadOnlyList<FlightPlan>> GetCollection(
        CancellationToken cancellationToken = default)
        {

            cancellationToken.ThrowIfCancellationRequested();

            FileInfo file = new(flightPlanFilePath);

            if (!file.Exists)
                throw new FileNotFoundException(
                    "The flight plan file was not found.",
                    flightPlanFilePath);

            if (file.Length > MaxFileSize)
                throw new InvalidDataException(
                    $"The flight plan file exceeds the {MaxFileSize} byte limit.");

            try
            {
                await using FileStream stream = File.OpenRead(flightPlanFilePath);

                List<FlightPlan> flightPlans =
                    await JsonSerializer.DeserializeAsync<List<FlightPlan>>(
                        stream,
                        options,
                        cancellationToken) ?? [];

                List<string> errors = [];

                for (int index = 0; index < flightPlans.Count; index++)
                {
                    FlightPlan flightPlan = flightPlans[index];

                    ValidationContext context = new(flightPlan);
                    List<ValidationResult> validationResults = [];

                    if (!Validator.TryValidateObject(
                            flightPlan,
                            context,
                            validationResults,
                            validateAllProperties: true))
                    {
                        foreach (ValidationResult result in validationResults)
                            errors.Add(
                                $"Item {index}: {result.ErrorMessage}");
                    }

                    if (flightPlan.ArrivalTime <= flightPlan.DepartureTime)
                        errors.Add(
                            $"Item {index}: arrival time must be after departure time.");
                }

                if (errors.Count > 0)
                    throw new InvalidDataException(
                        string.Join(Environment.NewLine, errors));


                return flightPlans;
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException(
                    "The flight plan JSON is malformed or contains invalid values.",
                    exception);
            }
        }

        /// <summary>Stores a flight plan in the JSON file.</summary>
        /// <param name="flightPlan">The flight plan to store</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction.</returns>
        public async Task<TransactionResult> FileFlightPlan(
            FlightPlan flightPlan,
            CancellationToken cancellationToken = default)
        {
            if (!Validation.ValidateFlightPlan(flightPlan))
                return TransactionResult.BadRequest;

            cancellationToken.ThrowIfCancellationRequested();

            await fileLock.WaitAsync(cancellationToken);

            try
            {
                List<FlightPlan> flightPlans =
                    [.. await GetCollection(cancellationToken)];
                flightPlans.Add(flightPlan);

                await WriteCollection(flightPlans, cancellationToken);

                try
                {
                    //Data Integrity Check: While a write may successfully happen, verify that one can retrieve the flightplan by ID
                    List<FlightPlan> renewedFlightPlans = [.. await GetCollection(cancellationToken)];
                    var existsFlightplanById = renewedFlightPlans.First(fp => fp.FlightPlanId.Equals(flightPlan.FlightPlanId));
                    return TransactionResult.Success;
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch
                {
                    return TransactionResult.Failure;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return TransactionResult.ServerError;
            }
            finally
            {
                fileLock.Release();
            }
        }


        /// <summary>Updates an existing flight plan.</summary>
        /// <param name="flightPlanId">The identifier of the flight plan to update</param>
        /// <param name="flightPlan">The updated flight plan</param>
        /// <param name="cancellationToken">Token used to cancel the operation</param>
        /// <returns>The result of the transaction</returns>
        public async Task<TransactionResult> UpdateFlightPlan(
            string flightPlanId,
            FlightPlan flightPlan,
            CancellationToken cancellationToken = default)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId)
                || !Validation.ValidateFlightPlan(flightPlan))
                return TransactionResult.BadRequest;

            cancellationToken.ThrowIfCancellationRequested();
            
            await fileLock.WaitAsync(cancellationToken);

            try
            {
                List<FlightPlan> flightPlans =
                    (await GetCollection(cancellationToken)).ToList();

                int index = flightPlans.FindIndex(
                    existing => existing.FlightPlanId == flightPlanId);

                if (index < 0)
                    return TransactionResult.NotFound;

                flightPlan.FlightPlanId = flightPlanId;
                flightPlans[index] = flightPlan;

                await WriteCollection(flightPlans, cancellationToken);
                return TransactionResult.Success;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return TransactionResult.ServerError;
            }
            finally
            {
                fileLock.Release();
            }
        }

        private async Task WriteCollection(
            IReadOnlyList<FlightPlan> flightPlans,
            CancellationToken cancellationToken)
        {
            string temporaryPath = flightPlanFilePath + ".tmp";

            try
            {
                await using (FileStream stream = File.Create(temporaryPath))
                {
                    await JsonSerializer.SerializeAsync(
                        stream,
                        flightPlans,
                        options,
                        cancellationToken);
                }

                File.Move(temporaryPath, flightPlanFilePath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

    }
}
