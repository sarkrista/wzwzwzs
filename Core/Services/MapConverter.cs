namespace Core.Services
{
	public static class MapConverter
	{
		public static (double topPercent, double leftPercent) LatLongToPercent(double latitude, double longitude)
		{
			double top = -0.45 * latitude + 66;
			double left = 0.2562 * longitude + 47;

			top = Math.Clamp(top, 0, 100);
			left = Math.Clamp(left, 0, 100);

			return (top, left);
		}

		public static (double latitude, double longitude) PercentToLatLong(double topPercent, double leftPercent)
		{
			double latitude = (66 - topPercent) / 0.45;
			double longitude = (leftPercent - 47) / 0.2562;

			return (latitude, longitude);
		}
	}
}