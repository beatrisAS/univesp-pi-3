using Microsoft.AspNetCore.Mvc;
using univesp_pi2.Models;
using Microsoft.AspNetCore.Identity;

namespace univesp_pi2.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        // O construtor agora recebe o UserManager para buscar o nome real no banco
        public LoginController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index() => View(new LoginViewModel());

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (ModelState.IsValid)
            {
                // 1. Tenta logar usando o banco de dados real (onde você criou a Silvia)
                var result = await _signInManager.PasswordSignInAsync(login.User, login.Password, login.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Busca o usuário no banco para pegar o nome dele
                    var user = await _userManager.FindByEmailAsync(login.User);
                    
                    // Salva na Session para o Layout exibir (ex: Silvia)
                    // Se não tiver nome cadastrado, usa a parte antes do @ do e-mail
                    var nomeParaExibir = user?.UserName?.Split('@')[0] ?? "Usuário";
                    HttpContext.Session.SetString("UserName", nomeParaExibir);

                    return RedirectToAction("Index", "Home");
                }
                
                // 2. Validação reserva para os usuários de teste fixos
                if ((login.User == "admin@ml3.com" && login.Password == "admin123"))
                {
                    HttpContext.Session.SetString("UserName", "Admin");
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
            }
            return View("Index", login);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}