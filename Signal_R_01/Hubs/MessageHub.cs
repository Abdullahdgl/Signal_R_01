using Microsoft.AspNetCore.SignalR;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signal_R_01.Hubs
{
	public class MessageHub : Hub
	{

		//public async Task SendMessageAsync(string message, IEnumerable<string> connectionIds)
		//public async Task SendMessageAsync(string message, string groupName, IEnumerable<string> connectionIds) 
		
		//public async Task SendMessageAsync(string message, IEnumerable<string> groups) 
		public async Task SendMessageAsync(string message, string groupName) 
		
		
		{
			#region caller
			//Sadece serverlara bildirim gönderen client'la iletişim kurar.
			//await Clients.Caller.SendAsync("receiveMessage", message);
			#endregion
			#region All
			//Server'a bağlı olan tüm client'larla iletişim kurar.
			//await Clients.All.SendAsync("receiveMessage", message);

			#endregion
			#region Other
			//Sadece Server'a bildirim gönderen client dışında server a bağlı olan tüm client'lara mesaj gönderir.
			//await Clients.Others.SendAsync("receiveMessage", message);

			#endregion

			#region Hub Clients Metotları
			#region AllExcept
			//Belirtilen Clientler hariç server a bağlı olan tüm clientlara bildiride bulunur.
			//await Clients.AllExcept(connectionIds).SendAsync("receiveMessage",message);

			#endregion
			#region Client
			// Server a bağlı olan clientlar arasında sadece belirli bir client a bildiride bulunmayı gerçekleştirebilmekteyiz.
			//await Clients.Client(connectionIds.First()).SendAsync("receiveMessage", message);
			#endregion
			#region Clients
			//Server a bağlı olan clientlar arasından sadece belirtilenlere bildiride bildiride bulunur.
			//await Clients.Clients(connectionIds).SendAsync("receiveMessage", message);
			#endregion
			#region Group

			//Belirtilen gruptaki tüm clientler a bildiride bulunan bir fonksiyondur.
			//öncelikle bir grup oluşturmamız lazım ki subscribe olsun. abonelik yöntemi gibi düşünmek lazım ve bunların üzeriden ilerleyelim

			//Clients.Group(groupName).SendAsync("receiveMessage", message);

			#endregion
			#region GroupExcept

			//belirtilen gruptaki belirtilen clientlar dışındaki tüm clientlara mesaj iletmemizi sağlayan bir fonksiyondur.

			//await Clients.GroupExcept(groupName,connectionIds).SendAsync("receiveMessage",message);

			#endregion
			#region Group
			//birden çok gruptaki clientlara bildiride bulunamamız sağlayan fonksiyondur.
			//await Clients.Groups(groups).SendAsync("receiveMessage", message);
			#endregion
			#region User
			//Autontication olan kullancının sadece tek bir Autontation olmuş olan kullanıcıya erişmemizi sağlar iken Users ise birden fazlasına erişmemizi sağlamaktadır.

			#endregion

			#region OthersInGroup
			//bildiride bulunan client haricinde gruptaki tüm client lara bildiride bulunan fonksiyondur.
			await Clients.OthersInGroup(groupName).SendAsync("receiveMessage", message);
			#endregion

			#endregion



		}


		public async override Task OnConnectedAsync()
		{
		 await	Clients.Caller.SendAsync("getConnectionId", Context.ConnectionId);
		}


		public async Task addGroup(string connectionId, string groupName)
		{
			await Groups.AddToGroupAsync(connectionId, groupName);
		}
	}
}
