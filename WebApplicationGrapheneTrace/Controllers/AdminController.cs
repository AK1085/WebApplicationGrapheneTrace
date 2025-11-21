using GrapheneTraceWebApplication.Data;
using GrapheneTraceWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace GrapheneTraceWebApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        //-------------------------------------------------------------------
        // PAGE: Upload Screen
        //-------------------------------------------------------------------
        public IActionResult Upload()
        {
            return View();
        }

        //-------------------------------------------------------------------
        // ACTION: Upload Multiple CSV Files
        //-------------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> UploadFiles(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                TempData["Message"] = "No files selected!";
                return RedirectToAction("Upload");
            }

            string uploadFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            int count = 0;

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                // Save file
                string filePath = Path.Combine(uploadFolder, file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Extract prefix + date
                var parts = file.FileName.Replace(".csv", "").Split('_');
                if (parts.Length != 2) continue;

                string prefix = parts[0];
                DateTime recorded = DateTime.ParseExact(parts[1], "yyyyMMdd", CultureInfo.InvariantCulture);

                // Match file to user
                var user = prefix switch
                {
                    "d13043b3" => await _userManager.FindByEmailAsync("john@example.com"),
                    "de0e9b2c" => await _userManager.FindByEmailAsync("david@example.com"),
                    "543d4676" => await _userManager.FindByEmailAsync("shone@example.com"),
                    "71e66ab3" => await _userManager.FindByEmailAsync("dray@example.com"),
                    "1c0fd777" => await _userManager.FindByEmailAsync("dan@example.com"),
                    _ => null
                };

                if (user == null) continue;

                //-------------------------------------------------------------------
                // CALCULATE MIN / MAX / AVG FROM CSV
                //-------------------------------------------------------------------
                var lines = System.IO.File.ReadAllLines(filePath);
                var numbers = lines.SelectMany(l => l.Split(',', StringSplitOptions.RemoveEmptyEntries))
                                   .Select(double.Parse)
                                   .ToList();

                double min = numbers.Min();
                double max = numbers.Max();
                double avg = numbers.Average();

                //-------------------------------------------------------------------
                // SAVE TO DATABASE
                //-------------------------------------------------------------------
                var entry = new PressureDataFile
                {
                    FileName = file.FileName,
                    Prefix = prefix,
                    IdentityUserId = user.Id,
                    RecordedDate = recorded,
                    UploadedAt = DateTime.UtcNow,
                    MinPressure = min,
                    MaxPressure = max,
                    AvgPressure = avg
                };

                _context.PressureDataFiles.Add(entry);
                count++;
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = $"{count} files imported successfully!";
            return RedirectToAction("Upload");
        }
    }
}
