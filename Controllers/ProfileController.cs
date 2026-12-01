using AA01_AutenticacionSegura.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Identity; using Microsoft.AspNetCore.Mvc;
namespace AA01_AutenticacionSegura.Controllers;
[Authorize] public class ProfileController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn):Controller
{
 public async Task<IActionResult> Index(){var user=await users.GetUserAsync(User);return View(user);}
 [HttpGet] public IActionResult ChangePassword()=>View();
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model){if(!ModelState.IsValid)return View(model);var user=await users.GetUserAsync(User);var result=await users.ChangePasswordAsync(user!,model.CurrentPassword,model.NewPassword);if(result.Succeeded){await signIn.RefreshSignInAsync(user!);ViewBag.Message="Contraseña actualizada correctamente.";ModelState.Clear();return View();}foreach(var e in result.Errors)ModelState.AddModelError(string.Empty,e.Description);return View(model);}
}
