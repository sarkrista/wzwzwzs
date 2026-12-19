using System.Text.Json.Serialization;

namespace Core.Models.Domain
{
	public class DailyForecast
	{
		[JsonPropertyName("precipitation_probability_max")]
		public List<int>? PrecipitationProbabilityMax { get; set; }

		[JsonPropertyName("precipitation_sum")]
		public List<double>? PrecipitationSum { get; set; }

		[JsonPropertyName("sunrise")]
		public List<DateTime>? Sunrise { get; set; }

		[JsonPropertyName("sunset")]
		public List<DateTime>? Sunset { get; set; }

		[JsonPropertyName("temperature_2m_max")]
		public List<double>? Temperature2mMax { get; set; }

		[JsonPropertyName("temperature_2m_min")]
		public List<double>? Temperature2mMin { get; set; }

		[JsonPropertyName("time")]
		public List<string>? Time { get; set; }

		[JsonPropertyName("weathercode")]
		public List<int>? WeatherCode { get; set; }

		[JsonPropertyName("winddirection_10m_dominant")]
		public List<int>? WindDirection10mDominant { get; set; }

		[JsonPropertyName("windspeed_10m_max")]
		public List<double>? Windspeed10mMax { get; set; }
	}
}