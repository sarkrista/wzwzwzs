using System.Text.Json.Serialization;

namespace Core.Models.Domain
{
	public class CurrentForecast
	{
		[JsonPropertyName("is_day")]
		public int IsDay { get; set; }

		[JsonPropertyName("time")]
		public DateTime Time { get; set; }
	}
}