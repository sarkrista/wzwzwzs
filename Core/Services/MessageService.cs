using Core.Models.UI;

namespace Core.Services
{
	public class MessageService
	{
		public event Action OnChange;

		public List<Message> Messages { get; set; } = new();

		public void Push(Message message, int durationSeconds = 4)
		{
			Messages.Add(message);

			OnChange?.Invoke();

			_ = RemoveAfterDelay(message, durationSeconds);
		}

		private async Task RemoveAfterDelay(Message message, int durationSeconds)
		{
			await Task.Delay(durationSeconds * 1000);

			Messages.Remove(message);
			OnChange?.Invoke();
		}
	}
}