using FlightPlanApi.Common;
using FlightPlanApi.Data;
using FlightPlanApi.Models;
using FlightPlanApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightPlanApi.Controllers
{
    /// <summary>
    /// A Rest API for tracking air traffic
    /// </summary>
    [Route("api/v1/flightplan")]
    [ApiController]
    [Authorize]
    public class FlightPlanController(IDatabaseAdapter databaseAdapter) : ControllerBase
    {
        private static readonly TimeSpan DefaultOperationTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan MaximumOperationTimeout = TimeSpan.FromSeconds(30);
        private readonly IDatabaseAdapter _databaseAdapter = databaseAdapter;

        /// <summary>
        /// Deletes a flight plan
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan id received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result describing whether the flight plan was deleted.</returns>
        [HttpDelete("{flightPlanId}")]
        public async Task<IActionResult> DeleteFlightPlan(string flightPlanId, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return BadRequest("Flight Plan Id is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                ct => _databaseAdapter.DeleteFlightPlanById(flightPlanId, ct),
                requestToken);

                return transactionResult switch
                {
                    TransactionResult.Success => Ok(),
                    TransactionResult.NotFound => StatusCode(StatusCodes.Status404NotFound),
                    TransactionResult.BadRequest => StatusCode(StatusCodes.Status400BadRequest),
                    _ => StatusCode(StatusCodes.Status500InternalServerError)
                };
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan Id is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Files a flight plan
        /// </summary>
        /// /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/v1/flightplan/file
        ///     {
        ///         "aircraft_identification": "N67SVS",
        ///         "aircraft_type": "PA-34 Piper Seneca",
        ///         "airspeed": 128,
        ///         "altitude": 12000,
        ///         "flight_type": "VFR",
        ///         "fuel_hours": 3,
        ///         "fuel_minutes": 41,
        ///         "departure_time": "2022-07-08T00:26:45Z",
        ///         "estimated_arrival_time": "2022-07-08T03:49:45Z",
        ///         "departing_airport": "KBXA",
        ///         "arrival_airport": "KNZY",
        ///         "route": "KBXA JOH J46 DMDUP J46 KNZY",
        ///         "remarks": "",
        ///         "number_onboard": 4
        ///     }
        /// </remarks>
        /// <param name="flightPlan">The flight plan data</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan data received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">The flight plan is valid but this system cannot process it</response>
        /// <returns>An action result describing whether the flight plan was stored.</returns>
        [HttpPost("{file}")]
        public async Task<IActionResult> FileFlightPlan(FlightPlan flightPlan, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlan(flightPlan))
                return BadRequest("Flight Plan is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                    ct => _databaseAdapter.FileFlightPlan(flightPlan, ct),
                    requestToken);

                return transactionResult switch
                {
                    TransactionResult.Success => Ok(),
                    TransactionResult.BadRequest => StatusCode(StatusCodes.Status400BadRequest),
                    TransactionResult.ServerError => StatusCode(StatusCodes.Status500InternalServerError),
                    _ => StatusCode(StatusCodes.Status500InternalServerError)
                };
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Retrieves a list of all flight plans
        /// </summary>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">Flight plans do not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result containing the stored flight plans.</returns>
        [HttpGet]
        public async Task<IActionResult> FlightPlanList(CancellationToken requestToken)
        {
            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                    ct => _databaseAdapter.GetAllFlightPlansAsync(ct),
                    requestToken);

                if (transactionResult.Count == 0)
                    return NotFound();

                return Ok(transactionResult);
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Retrieves a specific flight plan
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan id received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result containing the requested flight plan.</returns>
        [HttpGet("{flightPlanId}")]
        public async Task<IActionResult> GetFlightPlanById(string flightPlanId, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return BadRequest("Flight Plan Id is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                ct => _databaseAdapter.GetFlightPlanByIDAsync(flightPlanId, ct),
                requestToken);

                if (transactionResult.Count == 0)
                    return NotFound();

                return Ok(transactionResult);
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan Id is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Retrieves the departure airport for a specific flight plan
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan id received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result containing the departure airport.</returns>
        [HttpGet]
        [Route("airport/departure/{flightPlanId}")]
        public async Task<IActionResult> GetFlightPlanDepartureAirport(string flightPlanId, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return BadRequest("Flight Plan Id is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                ct => _databaseAdapter.GetFlightPlanByIDAsync(flightPlanId, ct),
                requestToken);

                if (transactionResult == null || transactionResult.Count == 0)
                {
                    return NotFound();
                }
                return Ok(transactionResult[0].DepartureAirport);
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan Id is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Retrieves a route for a specific flight plan
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan id received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result containing the flight route.</returns>
        [HttpGet]
        [Route("route/{flightPlanId}")]
        public async Task<IActionResult> GetFlightPlanRoute(string flightPlanId, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return BadRequest("Flight Plan Id is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
            ct => _databaseAdapter.GetFlightPlanByIDAsync(flightPlanId, ct),
            requestToken);

                if (transactionResult == null || transactionResult.Count == 0)
                {
                    return NotFound();
                }
                return Ok(transactionResult[0].Route);
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan Id is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Retrieves the duration of a specific flight plan
        /// </summary>
        /// <param name="flightPlanId">The flight plan identifier</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan id received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result containing the arrival airport.</returns>
        [HttpGet]
        [Route("time/enroute/{flightPlanId}")]
        public async Task<IActionResult> GetFlightPlanTimeEnRoute(string flightPlanId, CancellationToken requestToken)
        {
            if (!Validation.ValidateFlightPlanId(flightPlanId))
                return BadRequest("Flight Plan Id is invalid");

            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
            ct => _databaseAdapter.GetFlightPlanByIDAsync(flightPlanId, ct),
            requestToken);

                if (transactionResult == null || transactionResult.Count == 0)
                {
                    return NotFound();
                }

                var estimatedTimeEnroute = transactionResult[0].ArrivalTime - transactionResult[0].DepartureTime;
                return Ok(estimatedTimeEnroute);
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan Id is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }

        /// <summary>
        /// Modifies a specific flight plan
        /// </summary>
        /// <param name="flightPlan">The flight plan data</param>
        /// <param name="requestToken">For lifetime of the HTTP request, used to cancel the operation if the client disconnects</param>
        /// <response code="400">There is a problem with the flight plan data received</response>
        /// <response code="401">Request lacks authorization</response>
        /// <response code="404">The flight plan does not exist</response>
        /// <response code="499">The request was canceled by the client</response>
        /// <response code="500">System cannot process request</response>
        /// <returns>An action result describing whether the flight plan was updated.</returns>
        [HttpPut]
        public async Task<IActionResult> UpdateFlightPlan(FlightPlan flightPlan, CancellationToken requestToken)
        {
            try
            {
                var transactionResult = await ExecuteWithTimeoutAsync(
                    ct => _databaseAdapter.UpdateFlightPlan(flightPlan.FlightPlanId, flightPlan, ct),
                    requestToken);

                return transactionResult switch
                {
                    TransactionResult.Success => Ok(),
                    TransactionResult.NotFound => StatusCode(StatusCodes.Status404NotFound),
                    TransactionResult.BadRequest => StatusCode(StatusCodes.Status400BadRequest),
                    _ => StatusCode(StatusCodes.Status500InternalServerError)
                };
            }
            catch (OperationCanceledException) when (requestToken.IsCancellationRequested)
            {
                return StatusCode(499, "The request was canceled by the client");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Flight Plan is invalid");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// This teapot is implemented for anonymous authentication (and a sense of humor)
        /// </summary>
        /// <response code="418">Surely, you can't be serious? Yes, I am and stop calling me Shirley.</response>
        /// <returns>A 418 I'm a teapot response.</returns>
        [HttpGet]
        [Route("teapot/")]
        [AllowAnonymous]
        public IActionResult Teapot()
        {
            return StatusCode(StatusCodes.Status418ImATeapot);
        }

        /// <summary>
        /// Helper method to generate a cancellation token with rules
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="operation">Operation for Cancellation Token</param>
        /// <param name="timeout">TimeSpan</param>
        /// <param name="externalToken">CancellationToken</param>
        /// <returns>CancellationToken</returns>
        private async Task<T> ExecuteWithTimeoutAsync<T>(
            Func<CancellationToken, Task<T>> operation,
            CancellationToken externalToken = default)
        {
            var timeout = DefaultOperationTimeout <= MaximumOperationTimeout
                ? DefaultOperationTimeout
                : MaximumOperationTimeout;
            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken, timeoutCts.Token);

            return await operation(linkedCts.Token);
        }
    }
}
