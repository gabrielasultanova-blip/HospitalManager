using Hospital_Manager_Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Manager.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminInterface adminService;

        public AdminController(IAdminInterface adminService)
        {
            this.adminService = adminService;
        }
    }
}
