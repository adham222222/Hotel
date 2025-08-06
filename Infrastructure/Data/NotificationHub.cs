using Microsoft.AspNet.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Data
{
	[Authorize]
	public class NotificationHub : Microsoft.AspNetCore.SignalR.Hub
	{
		public async Task SendNotification(string message)
		{
			await Clients.All.SendAsync("ReceiveNotification", message);
		}
	}
}
