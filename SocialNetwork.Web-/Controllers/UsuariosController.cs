using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Dtos.identity.account;
using SocialNetwork.Application.Response;
using SocialNetwork.Application.Helpers.web;
using SocialNetwork.Identity.Response;
using SocialNetwork.Web.Helpers.Perfil;

namespace SocialNetwork.Web_.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuariosService usuarios_Service;
        private readonly PerfilHelper perfil_Helper;

        public UsuariosController(IUsuariosService usuariosService, PerfilHelper perfilHelper)
        {
            usuarios_Service = usuariosService;
            perfil_Helper = perfilHelper;
        }

        public ActionResult Home()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View(new LoginDto());
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            AuthenticationResponse authentication = await usuarios_Service.LoginAsync(loginDto);

            if (authentication != null && authentication.HasError != true)
            {
                HttpContext.Session.Set<AuthenticationResponse>("usuario", authentication);
                return RedirectToRoute(new { controller = "Publicaciones", action = "Index" });
            }
            else
            {
                loginDto.HasError = authentication.HasError;
                loginDto.Error = authentication.Error;
                return View(loginDto);
            }
        }

        public IActionResult Register()
        {
            return View(new RegisterDto());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                return View(registerDto);
            }

            var origen = Request.Headers["origin"];
            RegisterResponse response = await usuarios_Service.RegisterAsync(registerDto, origen);

            if (!response.HasError)
            {
                registerDto = await perfil_Helper.LoadPhoto(registerDto, file);
            }

            if (registerDto.Foto != null)
            {
                await usuarios_Service.UploadPhotoAsync(registerDto);
            }

            if (response.HasError)
            {
                registerDto.HasError = response.HasError;
                registerDto.Error = response.Error;

                return View(registerDto);
            }

            return RedirectToRoute(new { controller = "Usuarios", action = "Index" });
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            string response = await usuarios_Service.ConfirmEmailAsync(userId, token);
            return View("ConfirmEmail", response);
        }

        public async Task<IActionResult> LogOut()
        {
            await usuarios_Service.SignOutAsync();
            HttpContext.Session.Remove("usuario");

            return RedirectToRoute(new { controller = "Usuarios", action = "Home" });
        }

        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return View(forgotPasswordDto);
            }

            var origin = Request.Headers["origin"];

            ForgotPasswordResponse response = await usuarios_Service.ForgotPasswordAsync(forgotPasswordDto, origin);

            if (response.HasError)
            {
                forgotPasswordDto.HasError = response.HasError;
                forgotPasswordDto.Error = response.Error;
                return View(forgotPasswordDto);
            }
            return RedirectToRoute(new { controller = "Usuarios", action = "Index" });
        }

        public IActionResult ResetPassword(string token)
        {
            return View(new ResetPasswordDto { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return View(resetPasswordDto);
            }

            ResetPasswordResponse response = await usuarios_Service.ResetPasswordAsync(resetPasswordDto);

            if (response.HasError)
            {
                resetPasswordDto.HasError = response.HasError;
                resetPasswordDto.Error = response.Error;
                return View(resetPasswordDto);
            }
            return RedirectToRoute(new { controller = "Usuarios", action = "Index" });
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
