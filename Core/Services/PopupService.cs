using Microsoft.AspNetCore.Components;

namespace Core.Services
{
	public class PopupService
	{
		public event Action? OnChange;

		public Dictionary<string, object>? ComponentParameters { get; private set; }
		public Type? ComponentType { get; private set; }
		public bool IsVisible { get; private set; }

		public void Close()
		{
			IsVisible = false;
			ComponentType = null;
			ComponentParameters = null;
			OnChange?.Invoke();
		}

		public void Show<TComponent>(Dictionary<string, object>? parameters = null) where TComponent : IComponent
		{
			ComponentType = typeof(TComponent);
			ComponentParameters = parameters;
			IsVisible = true;
			OnChange?.Invoke();
		}
	}
}