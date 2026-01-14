using System.Threading.Tasks;
using CctvWebsite.Contexts;
using CctvWebsite.Helpers;
using CctvWebsite.Models;
using CctvWebsite.ViewModels.TeamMemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CctvWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class TeamMemberController : Controller
    {
        private readonly CctvDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _folderPath;
        public TeamMemberController(CctvDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var members = await _context.TeamMembers.Select(teamMember => new TeamMemberGetVM
            {
                Id = teamMember.Id,
                FullName = teamMember.FullName,
                ImagePath = teamMember.ImagePath,
                SpecialityName = teamMember.Speciality.Name
            }).ToListAsync();

            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _sendSpecialitiesWithViewBag();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TeamMemberCreateVM vm)
        {
            await _sendSpecialitiesWithViewBag();

            if (!ModelState.IsValid)
                return View(vm);

            var isExistSpeciality = await _context.Specialities.AnyAsync(s => s.Id == vm.SpecialityID);

            if (!isExistSpeciality)
            {
                ModelState.AddModelError("SpecialityId", "This Speciality not found!");
                return View(vm);
            }

            if (!vm.ImageFile.CheckSize(2))
            {
                ModelState.AddModelError("ImageFile", "Image size must be max 2MB");
            }

            if (!vm.ImageFile.CheckType("image"))
            {
                ModelState.AddModelError("ImageFile", "Image format is not valid");
                return View(vm);
            }

            string uniqueFileName = await vm.ImageFile.FileUploadAsync(_folderPath);

            TeamMember teamMember = new TeamMember
            {
                Id = vm.Id,
                FullName = vm.FullName,
                ImagePath = uniqueFileName,
                SpecialityID = vm.SpecialityID
            };
            await _context.TeamMembers.AddAsync(teamMember);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);

            if (teamMember == null)
                return BadRequest();

            _context.TeamMembers.Remove(teamMember);
            await _context.SaveChangesAsync();

            string deletedImagePath = Path.Combine(_folderPath, teamMember.ImagePath);

            FileHelper.FileDelete(deletedImagePath);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);

            if (teamMember == null)
                return BadRequest();

            TeamMemberUpdateVM vm = new TeamMemberUpdateVM
            {
                Id = teamMember.Id,
                FullName = teamMember.FullName,
                SpecialityID = teamMember.SpecialityID,
            };

            await _sendSpecialitiesWithViewBag();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(TeamMemberUpdateVM vm)
        {
            await _sendSpecialitiesWithViewBag();

            if (!ModelState.IsValid)
                return View(vm);

            var isExistSpeciality = await _context.Specialities.AnyAsync(s => s.Id == vm.SpecialityID);

            if (!isExistSpeciality)
            {
                ModelState.AddModelError("SpecialityId", "This Speciality not found!");
                return View(vm);
            }

            if (!vm.ImageFile?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("ImageFile", "Image size must be max 2MB");
            }

            if (!vm.ImageFile?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("ImageFile", "Image format is not valid");
                return View(vm);
            }

            var existTeamMember = await _context.TeamMembers.FindAsync(vm.Id);

            if (existTeamMember == null)
                return BadRequest();

            existTeamMember.FullName = vm.FullName;
            existTeamMember.SpecialityID = vm.SpecialityID;

            if (vm.ImageFile is { }) 
            {
                string newImagePath = await vm.ImageFile.FileUploadAsync(_folderPath);

                string deletedImagePath = Path.Combine(_folderPath, existTeamMember.ImagePath);
                FileHelper.FileDelete(deletedImagePath);

                existTeamMember.ImagePath = newImagePath;
            }

            _context.TeamMembers.Update(existTeamMember);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task _sendSpecialitiesWithViewBag()
        {
            var specialities = await _context.Specialities.Select(s => new SelectListItem()
            {
                Value = s.Id.ToString(),
                Text = s.Name
            }).ToListAsync();

            ViewBag.Specialities = specialities;
        }
    }
}
