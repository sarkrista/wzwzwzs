using Core.Models.Domain;
using System.Net;
using System.Text.Json;

namespace Core.Services
{
	public class GeocodingResponse
	{
		public List<Location>? Results { get; set; }
	}

	public class GeocodingService
	{
		private const string _searchUrl = "https://geocoding-api.open-meteo.com/v1/search";

		private readonly HttpClient _http;

		public GeocodingService(HttpClient http)
		{
			_http = http;
		}

		public async Task GetCityByCoordinates(double lat, double lon)
		{
			throw new NotImplementedException();
		}

		public async Task<GeocodingResponse?> GetCoordinatesByCity(string city)
		{
			var url = $"{_searchUrl}?name={Uri.EscapeDataString(city)}";

			using var response = await _http.GetAsync(url);

			if (response.StatusCode == HttpStatusCode.NoContent)
			{
				return null;
			}

			response.EnsureSuccessStatusCode();

			var json = await response.Content.ReadAsStringAsync();
			if (string.IsNullOrWhiteSpace(json))
			{
				return null;
			}

			return JsonSerializer.Deserialize<GeocodingResponse>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
	}
}