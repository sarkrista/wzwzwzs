using Core.Models.Domain;

namespace Core.Services
{
	public class MoonPhaseService
	{
		public static int GetPhaseIndex(string? phaseName) => phaseName?.ToLowerInvariant() switch
		{
			"new moon" => 0,
			"waxing crescent" => 1,
			"first quarter" => 2,
			"waxing gibbous" => 3,
			"full moon" => 4,
			"waning gibbous" => 5,
			"last quarter" or "third quarter" => 6,
			"waning crescent" => 7,
			_ => 0
		};

		public MoonPhase GetCurrentMoonPhase(DateTime? date = null)
		{
			var targetDate = (date ?? DateTime.UtcNow).ToUniversalTime();

			var knownNewMoon = new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);
			const double lunarCycleDays = 29.53058867;

			double totalDays = (targetDate - knownNewMoon).TotalDays;
			double currentCycleProgress = (totalDays % lunarCycleDays) / lunarCycleDays;
			if (currentCycleProgress < 0)
				currentCycleProgress += 1.0;

			int phaseIndex = (int)Math.Round(currentCycleProgress * 8) % 8;

			int illumination = (int)Math.Round((1 - Math.Cos(currentCycleProgress * 2 * Math.PI)) / 2 * 100);

			string phaseName = phaseIndex switch
			{
				0 => "New Moon",
				1 => "Waxing Crescent",
				2 => "First Quarter",
				3 => "Waxing Gibbous",
				4 => "Full Moon",
				5 => "Waning Gibbous",
				6 => "Last Quarter",
				7 => "Waning Crescent",
				_ => "New Moon"
			};

			return new MoonPhase
			{
				PhaseIndex = phaseIndex,
				PhaseName = phaseName,
				Illumination = illumination
			};
		}
	}
}