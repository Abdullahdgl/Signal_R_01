using Microsoft.AspNetCore.SignalR;
using Signal_R_01.Hubs;
using System.Threading.Tasks;

namespace Signal_R_01.Business
{
	public class MyBusiness
	{
		 readonly IHubContext<MyHub> _hubContext;

		public MyBusiness(IHubContext<MyHub> hubContext)
		{
			_hubContext = hubContext;
		}


		public async Task SendMessageAsync(string message)
		{

			await _hubContext.Clients.All.SendAsync("ReceiveMessage", message);
		}

	}
}
