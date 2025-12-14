using Microsoft.AspNetCore.Mvc;
using romanunderground.Models;
using romanunderground.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.IO;
using System.Linq; // Penting untuk LINQ (Where, OrderBy)

namespace romanunderground.Controllers
{
    public class FighterController : Controller
    {
        private readonly FighterService _fighterService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FighterController(FighterService fighterService, IWebHostEnvironment webHostEnvironment)
        {
            _fighterService = fighterService;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. DAFTAR / REGISTER
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Fighter fighter)
        {
            if (ModelState.IsValid)
            {
                if (fighter.ImageFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + fighter.ImageFile.FileName;
                    string filePath = Path.Combine(folder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await fighter.ImageFile.CopyToAsync(fileStream);
                    }
                    fighter.ProfileImage = "/images/" + uniqueFileName;
                }
                else
                {
                    fighter.ProfileImage = "https://placehold.co/400x400?text=No+Image";
                }

                await _fighterService.CreateAsync(fighter);
                TempData["SuccessMessage"] = "Pendaftaran berhasil! Silakan Login.";
                return RedirectToAction("Login");
            }
            return View(fighter);
        }

        // 2. LOGIN
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _fighterService.LoginAsync(username, password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index"); // Bisa diganti ke "Explore" kalau mau langsung swipe
            }

            ViewBag.Error = "Username atau Password salah!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // 3. FITUR INDEX & DETAILS
        public async Task<IActionResult> Index()
        {
            var fighters = await _fighterService.GetAllAsync();
            return View(fighters);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var fighter = await _fighterService.GetByIdAsync(id);
            if (fighter == null) return NotFound();
            return View(fighter);
        }

        // 4. FITUR REQUEST MATCH
        public async Task<IActionResult> RequestMatch(string id)
        {
            var senderId = HttpContext.Session.GetString("UserId");
            if (senderId == null) return RedirectToAction("Login");

            var targetFighter = await _fighterService.GetByIdAsync(id);
            if (targetFighter == null) return NotFound();

            var newRequest = new SparringRequest
            {
                SenderId = senderId,
                SenderName = HttpContext.Session.GetString("UserName"),
                TargetId = targetFighter.Id,
                TargetName = targetFighter.Name
            };

            return View(newRequest);
        }

        [HttpPost]
        public async Task<IActionResult> RequestMatch(SparringRequest request)
        {
            var senderId = HttpContext.Session.GetString("UserId");
            if (senderId == null) return RedirectToAction("Login");

            request.SenderId = senderId;
            request.SenderName = HttpContext.Session.GetString("UserName");
            request.Status = "Pending";

            if (ModelState.IsValid)
            {
                await _fighterService.CreateRequestAsync(request);
                TempData["SuccessMessage"] = $"Tantangan ke {request.TargetName} berhasil dikirim! Status: Pending.";
                return RedirectToAction("Index");
            }

            return View(request);
        }

        // ==========================================
        // 5. FITUR EXPLORE (TINDER STYLE) - BARU!
        // ==========================================
        public async Task<IActionResult> Explore()
        {
            var myId = HttpContext.Session.GetString("UserId");
            if (myId == null) return RedirectToAction("Login");

            var allFighters = await _fighterService.GetAllAsync();

            // Ambil 1 Petarung Acak (Selain Diri Sendiri)
            var randomFighter = allFighters
                .Where(f => f.Id != myId)
                .OrderBy(x => Guid.NewGuid()) // Randomize
                .FirstOrDefault();

            if (randomFighter == null)
            {
                TempData["SuccessMessage"] = "Belum ada lawan lain di arena saat ini.";
                return RedirectToAction("Index");
            }

            return View(randomFighter);
        }
    }
}