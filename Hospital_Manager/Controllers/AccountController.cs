using Data_Hospital_Manager.Entities;
using Hospital_Manager.ViewModels.User;
using Hospital_Manager_Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital_Manager.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> signInManager;
        private readonly UserManager<User> userManager;
        private readonly IHospitalService hospitalService;
        private readonly IDoctorService doctorService;
        private readonly IPatientService patientService;


        public AccountController(SignInManager<User> signInManager, UserManager<User> userManager, IHospitalService hospitalService, IDoctorService doctorService, IPatientService patientService)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.hospitalService = hospitalService;
            this.doctorService = doctorService;
            this.patientService = patientService;
        }

        private async Task PopulateRegisterDropdowns() //GetAll hospitals
        {
            ViewBag.Hospitals = new SelectList(await hospitalService.GetAllHospitalsAsync(), "Id", "Name");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //stranichkata se svyrzva s tova, prowerkite vyv validaciata e drugo ot tova
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.FindByNameAsync(model.Username);

            if( user != null && await userManager.IsInRoleAsync(user, "Doctor"))
            {
                var doctor = await doctorService.GetDoctorByUserIdAsync(user.Id);

                if( doctor == null || !doctor.IsAccepted)
                {
                    ModelState.AddModelError("", "Вашият акаунт все още не е одобрен от администратора.");

                    return View(model);
                }
            }

            var result = await signInManager.PasswordSignInAsync(
                model.Username,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }

            ModelState.AddModelError("", "Невалидно потребителско име или парола.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> RegisterAsync()
        {
            await PopulateRegisterDropdowns();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {

            if (model.Role != "Doctor" && model.Role != "Patient")
            {
                ModelState.AddModelError("Role", "Choose a role");
            }

            if (model.Role == "Doctor")
            {
                if (string.IsNullOrWhiteSpace(model.Specialty))
                {
                    ModelState.AddModelError("Specialty", "Specialty is required for doctors.");
                }

                var hospital = await hospitalService.GetAllHospitalsAsync();

                if (!hospital.Any(h => h.Id == model.HospitalId))
                {
                    ModelState.AddModelError("HospitalId", "Invalid hospital selection.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateRegisterDropdowns();
                return View(model);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var roleResult = await userManager.AddToRoleAsync(user, model.Role);

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Failed to assign role to user.");
                }

                if (model.Role == "Doctor")
                {
                    var doctor = new Doctor
                    {
                        UserId = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        Specialty = model.Specialty,
                        HospitalId = model.HospitalId.Value,
                        IsAccepted = false
                    };
                    await doctorService.AddDoctorAsync(doctor);
                }
                else if (model.Role == "Patient")
                {
                    var patient = new Patient
                    {
                        UserId = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber
                    };
                    await patientService.AddPatientAsync(patient);
                }

                return RedirectToAction("Login");

            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            await PopulateRegisterDropdowns();

            return View(model);
        }
    
  
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
