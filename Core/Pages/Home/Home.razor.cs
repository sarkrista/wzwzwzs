using Core.Models.Domain;
using Core.Pages.Home.Components;
using Core.Services;
using Microsoft.AspNetCore.Components;

namespace Core.Pages.Home
{
	public partial class Home : ComponentBase
	{
		public bool isDay;
		private ChartTab chartTab;
		private MessageService messageService;
		public Forecast CurrentHourlyForecast { get; set; }
		public Forecast? Forecast { get; set; }
		public Location? Location { get; set; }
		public (double lat, double lon) MarkerPosition { get; set; }
		public int MoonPhase { get; set; }
		public string searchText { get; set; }
		public string timeOfDay { get; set; }

		public void Dispose()
		{
			messageService.OnChange -= StateHasChanged;
		}

		public void ResetState()
		{
			Location = null;
			Forecast = null;
			MarkerPosition = new(-1.0d, -1.0d);
		}

		protected override async Task OnInitializedAsync()
		{
			messageService = MessageService;

			messageService.OnChange += StateHasChanged;
		}

		private void HandleMoonPhaseUpdated(int newPhase)
		{
			MoonPhase = newPhase;
		}
	}
}