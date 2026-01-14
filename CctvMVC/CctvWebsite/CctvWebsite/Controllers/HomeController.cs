using System.Diagnostics;
using System.Threading.Tasks;
using CctvWebsite.Contexts;
using CctvWebsite.Models;
using CctvWebsite.ViewModels.TeamMemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CctvWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CctvDbContext _context;

        public HomeController(ILogger<HomeController> logger, CctvDbContext context)
        {
            _logger = logger;
            _context = context; 
        }

        public async Task<IActionResult> Index()
        {
            var members = await _context.TeamMembers.Select(t => new TeamMemberGetVM 
            {
                Id = t.Id,
                FullName = t.FullName,
                ImagePath = t.ImagePath,
                SpecialityName = t.Speciality.Name
            }).ToListAsync();

            return View(members);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
