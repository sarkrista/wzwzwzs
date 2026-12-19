using System.Text.Json.Serialization;

namespace Core.Models.Domain
{
	public class Forecast
	{
		[JsonPropertyName("current")]
		public CurrentForecast Current { get; set; }

		[JsonPropertyName("daily")]
		public DailyForecast Daily { get; set; }

		[JsonPropertyName("elevation")]
		public double Elevation { get; set; }

		[JsonPropertyName("generationtime_ms")]
		public double GenerationTimeMs { get; set; }

		[JsonPropertyName("hourly")]
		public HourlyForecast Hourly { get; set; }

		[JsonPropertyName("latitude")]
		public double Latitude { get; set; }

		[JsonPropertyName("longitude")]
		public double Longitude { get; set; }

		[JsonPropertyName("timezone")]
		public string Timezone { get; set; }

		[JsonPropertyName("timezone_abbreviation")]
		public string TimezoneAbbreviation { get; set; }

		[JsonPropertyName("utc_offset_seconds")]
		public int UtcOffsetSeconds { get; set; }
	}
}