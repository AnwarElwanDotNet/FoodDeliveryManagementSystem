using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAL.UserModels;
using FoodDeliverySystem.Areas.admin.ViewModels;

namespace FoodDeliverySystem.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public RoleManagementController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.Where(u => u.IsActive).ToListAsync();
            var model = new List<UserRoleViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    Email = user.Email,
                    Roles = roles
                });
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditRole(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null || !user.IsActive)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();

            var model = new EditUserRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                AllRoles = allRoles,
                SelectedRoles = userRoles
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditRole(EditUserRoleViewModel model, List<string> selectedRoles)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null || !user.IsActive)
            {
                return NotFound();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            selectedRoles ??= new List<string>();

            var result = await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selectedRoles));
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "فشل في تحديث الصلاحيات القديمة.");
                model.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
                model.SelectedRoles = selectedRoles; 
                return View(model);
            }

            result = await _userManager.AddToRolesAsync(user, selectedRoles.Except(currentRoles));
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "فشل في إضافة الصلاحيات الجديدة.");
                model.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
                model.SelectedRoles = selectedRoles; 
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = false;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                TempData["Error"] = "فشل تعطيل الحساب.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}