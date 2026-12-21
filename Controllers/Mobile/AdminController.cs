using e_commerce_system.Context;
using e_commerce_system.Enum;
using e_commerce_system.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace e_commerce_system.Controllers.Mobile
{
    [Route("api/mobile/[Controller]/[action]")]
	[ApiController]
    public class AdminController : BaseController
    {
        private readonly MainAppDbContet _context;
        private readonly AdminService _adminService;
       

        public AdminController(MainAppDbContet context, AdminService adminService)
        {
            _context = context;
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard([FromQuery] DashboardPeriod period=DashboardPeriod.Last7Days)
        {

            if (!System.Enum.IsDefined(typeof(DashboardPeriod), period))
                return BadRequest(ErrorResponse("Invalid period specified.",StatusCodes.Status400BadRequest.ToString()));
            
            var dashboardData = await _adminService.GetDashboardDataAsync(period);
            return Ok(SuccessResponse(dashboardData));  
       

    }




    }

}