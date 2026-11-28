using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FlightPlanApi.Models
{
    /// <summary>Represents a filed flight plan.</summary>
    public class FlightPlan
    {
        /// <summary>Unique identifier for the flight plan.</summary>
        [Required]
        public string FlightPlanId { get; set; } = string.Empty;
        /// <summary>Aircraft registration or identification.</summary>
        [Required]
        public string AircraftIdentification { get; set; } = string.Empty;
        /// <summary>Aircraft model or type.</summary>
        [Required]
        public string AircraftType { get; set; } = string.Empty;
        /// <summary>Planned airspeed.</summary>
        [Range(1, 1000)]
        public int Airspeed { get; set; }
        /// <summary>Planned altitude.</summary>
        [Range(1, 100000)]
        public int Altitude { get; set; }

        /// <summary>Type of flight, such as VFR or IFR.</summary>
        public string FlightType { get; set; } = string.Empty;
        /// <summary>Planned fuel endurance in hours.</summary>
        [Range(1, 16)]
        public int FuelHours { get; set; }
        /// <summary>Additional planned fuel endurance in minutes.</summary>
        [Range(0, 60)]
        public int FuelMinutes { get; set; }

        /// <summary>Planned departure time.</summary>
        public DateTime DepartureTime { get; set; }

        /// <summary>Estimated arrival time.</summary>
        [JsonPropertyName("estimated_arrival_time")]
        public DateTime ArrivalTime { get; set; }
        /// <summary>Departure airport identifier.</summary>
        [Required]
        [JsonPropertyName("departing_airport")]
        public string DepartureAirport { get; set; } = string.Empty;
        /// <summary>Arrival airport identifier.</summary>
        [Required]
        public string ArrivalAirport { get; set; } = string.Empty;
        /// <summary>Planned route.</summary>
        [Required]
        public string Route { get; set; } = string.Empty;

        /// <summary>Optional remarks about the flight plan.</summary>
        public string? Remarks { get; set; }
        /// <summary>Number of people onboard.</summary>
        [Range(1, 600)]
        [JsonPropertyName("number_onboard")]
        public int NumberOnBoard { get; set; }
    }
}
