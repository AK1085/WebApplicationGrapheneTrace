using GrapheneTraceWebApplication.Data;
using GrapheneTraceWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrapheneTraceWebApplication.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // -------------------------------------------------------
        // DASHBOARD HOME
        // -------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (User.IsInRole("Admin"))
            {
                var allFiles = await _context.PressureDataFiles
                    .OrderByDescending(f => f.RecordedDate)
                    .ToListAsync();

                return View("AdminDashboard", allFiles);
            }

            var myFiles = await _context.PressureDataFiles
                .Where(f => f.IdentityUserId == user.Id)
                .OrderByDescending(f => f.RecordedDate)
                .ToListAsync();

            return View("PatientDashboard", myFiles);
        }

        // -------------------------------------------------------
        // VIEW FILE (CSV PROCESSING)
        // -------------------------------------------------------
        public async Task<IActionResult> ViewFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return NotFound();

            // Locate file record in DB
            var fileRecord = await _context.PressureDataFiles
                .FirstOrDefaultAsync(f => f.FileName == fileName);

            if (fileRecord == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            // Permission check
            if (!User.IsInRole("Admin") && fileRecord.IdentityUserId != user.Id)
                return Unauthorized();

            // Build path
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

            if (!System.IO.File.Exists(path))
                return NotFound("CSV file missing.");

            // --- READ CSV ---
            string[] lines = await System.IO.File.ReadAllLinesAsync(path);

            double[,] fullMatrix = ConvertCsvToMatrix(lines);

            // --- DOWNSAMPLE TO 8x8 MATRIX ---
            double[,] smallMatrix = Downsample(fullMatrix, 8, 8);

            // --- CALCULATE SUMMARY ---
            double min = fullMatrix.Cast<double>().Min();
            double max = fullMatrix.Cast<double>().Max();
            double avg = fullMatrix.Cast<double>().Average();

            var viewModel = new CsvResultViewModel
            {
                FileName = fileName,
                SmallMatrix = smallMatrix,
                MinPressure = min,
                MaxPressure = max,
                AvgPressure = avg
            };

            return View("CsvViewer", viewModel);
        }

        // -------------------------------------------------------
        // Convert CSV → double[,]
        // -------------------------------------------------------
        private double[,] ConvertCsvToMatrix(string[] lines)
        {
            int rows = lines.Length;
            int cols = lines[0].Split(',').Length;
            double[,] matrix = new double[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                var parts = lines[r].Split(',');
                for (int c = 0; c < parts.Length; c++)
                {
                    matrix[r, c] = double.Parse(parts[c]);
                }
            }

            return matrix;
        }

        // -------------------------------------------------------
        // Downsample fullMatrix → targetRows × targetCols
        // -------------------------------------------------------
        private double[,] Downsample(double[,] matrix, int targetRows, int targetCols)
        {
            int originalRows = matrix.GetLength(0);
            int originalCols = matrix.GetLength(1);

            double rowScale = originalRows / (double)targetRows;
            double colScale = originalCols / (double)targetCols;

            double[,] small = new double[targetRows, targetCols];

            for (int r = 0; r < targetRows; r++)
            {
                for (int c = 0; c < targetCols; c++)
                {
                    int startR = (int)(r * rowScale);
                    int endR = (int)((r + 1) * rowScale);

                    int startC = (int)(c * colScale);
                    int endC = (int)((c + 1) * colScale);

                    double sum = 0;
                    int count = 0;

                    for (int rr = startR; rr < endR; rr++)
                    {
                        for (int cc = startC; cc < endC; cc++)
                        {
                            sum += matrix[rr, cc];
                            count++;
                        }
                    }

                    small[r, c] = sum / Math.Max(count, 1);
                }
            }

            return small;
        }
    }
}
