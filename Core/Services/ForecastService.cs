using Core.Models.Domain;
using System.Net.Http.Json;

namespace Core.Services
{
	public class ForecastService
	{
		public async Task<Forecast> GetDaily(Location location)
		{
			string startDate = DateTime.Today.ToString("yyyy-MM-dd");
			string endDate = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

			string url = $"https://api.open-meteo.com/v1/forecast?" +
				$"latitude={location.Latitude}&longitude={location.Longitude}" +
				$"&daily=temperature_2m_max,temperature_2m_min,precipitation_sum," +
				$"windspeed_10m_max,winddirection_10m_dominant,precipitation_probability_max,weathercode" +
				$"&current=is_day&daily=sunrise,sunset&timezone=auto" +
				$"&start_date={startDate}&end_date={endDate}";

			using HttpClient client = new HttpClient();

			return await client.GetFromJsonAsync<Forecast>(url);
		}

		public async Task<Forecast> GetHourly(Location location, DateTime day)
		{
			string date = day.ToString("yyyy-MM-dd");

			string url =
				$"https://api.open-meteo.com/v1/forecast?" +
				$"latitude={location.Latitude}" +
				$"&longitude={location.Longitude}" +
				$"&hourly=temperature_2m,precipitation_probability,weathercode,windspeed_10m,winddirection_10m" +
				$"&start_date={date}" +
				$"&end_date={date}" +
				$"&timezone=auto";

			using HttpClient http = new HttpClient();
			return await http.GetFromJsonAsync<Forecast>(url);
		}
	}
}