using GrapheneTraceWebApplication.Data;
using GrapheneTraceWebApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace GrapheneTraceWebApplication.Controllers
{
    public class DataImportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DataImportController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // MAIN IMPORT FUNCTION
        public async Task<IActionResult> Import()
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(uploadFolder))
                return Content("uploads folder not found");

            var csvFiles = Directory.GetFiles(uploadFolder, "*.csv");

            foreach (var filePath in csvFiles)
            {
                var fileName = Path.GetFileName(filePath);

                string prefix = fileName.Split('_')[0];
                string dateText = fileName.Split('_')[1].Replace(".csv", "");

                DateTime parsedDate = DateTime.ParseExact(dateText, "yyyyMMdd", null);

                IdentityUser user = prefix switch
                {
                    "d13043b3" => await _userManager.FindByEmailAsync("john@example.com"),
                    "de0e9b2c" => await _userManager.FindByEmailAsync("david@example.com"),
                    "543d4676" => await _userManager.FindByEmailAsync("shone@example.com"),
                    "71e66ab3" => await _userManager.FindByEmailAsync("dray@example.com"),
                    "1c0fd777" => await _userManager.FindByEmailAsync("dan@example.com"),
                    _ => null
                };

                if (user == null)
                    continue;

                // Make sure it doesn't duplicate
                if (_context.PressureDataFiles.Any(x => x.FileName == fileName))
                    continue;

                _context.PressureDataFiles.Add(new PressureDataFile
                {
                    FileName = fileName,
                    Prefix = prefix,
                    IdentityUserId = user.Id,
                    RecordedDate = parsedDate,
                    UploadedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return Content("Import complete!");
        }
    }
}
