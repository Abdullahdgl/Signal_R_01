using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Signal_R_01.Business;
using Signal_R_01.Hubs;
using System.Threading.Tasks;

namespace Signal_R_01.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class HomeController : ControllerBase
	{
		readonly MyBusiness _myBusiness;
		readonly IHubContext<MyHub> _hubContext;

		public HomeController(MyBusiness myBusiness, IHubContext<MyHub> hubContext )
		{
			_myBusiness = myBusiness;
			_hubContext = hubContext;
		}


		[HttpGet("{message}")]
		public async Task<IActionResult> Index(string message)
		{

			await _myBusiness.SendMessageAsync(message);
			return Ok();
		}

	}
}
