using System.Text.Json.Serialization;

namespace Core.Models.Domain
{
	public class HourlyForecast
	{
		[JsonPropertyName("precipitation_probability")]
		public List<int> RainChance { get; set; }

		[JsonPropertyName("temperature_2m")]
		public List<double> Temperature { get; set; }

		[JsonPropertyName("time")]
		public List<string> Time { get; set; }

		[JsonPropertyName("weathercode")]
		public List<int> WeatherCode { get; set; }

		[JsonPropertyName("winddirection_10m")]
		public List<int> WindDirection { get; set; }

		[JsonPropertyName("windspeed_10m")]
		public List<double> WindSpeed { get; set; }
	}
}