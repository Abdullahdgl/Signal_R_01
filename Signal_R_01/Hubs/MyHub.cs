using Microsoft.AspNetCore.SignalR;
using Signal_R_01.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signal_R_01.Hubs
{
	public class MyHub :Hub<IMessageClient>
	{
		static List<string> clients = new List<string>();


		//public async Task SendMessageAsync(string message)
		//{

		//	 await Clients.All.SendAsync("ReceiveMessage", message);
		//}


		public override async Task OnConnectedAsync()
		{
			clients.Add(Context.ConnectionId);
			//await Clients.All.SendAsync("clients", clients);
			//await Clients.All.SendAsync("UserJoined", Context.ConnectionId);
		await Clients.All.Clients(clients);
		await Clients.All.UserJoined(Context.ConnectionId);
		
		}


		public override async Task OnDisconnectedAsync(System.Exception exception)
		{
			clients.Remove(Context.ConnectionId);
			await Clients.All.Clients(clients);
			await Clients.All.UserLeaved(Context.ConnectionId);

		}
	}
}
 