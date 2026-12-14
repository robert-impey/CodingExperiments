using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Models;
using RazorPagesMovie.Utilities;

namespace RazorPagesMovie.Pages.Schedules
{
    public class IndexModel : PageModel
    {
        private readonly RazorPagesMovie.Models.MovieContext _context;

        public IndexModel(RazorPagesMovie.Models.MovieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FileUpload FileUpload { get; set; } = new();

        public IList<Schedule> Schedule { get; private set; } = new List<Schedule>();

        public async Task OnGetAsync()
        {
            Schedule = await _context.Schedule.AsNoTracking().ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Perform an initial check to catch FileUpload class
            // attribute violations.
            if (!ModelState.IsValid)
            {
                Schedule = await _context.Schedule.AsNoTracking().ToListAsync();
                return Page();
            }

            var publicFile = FileUpload.UploadPublicSchedule;
            var privateFile = FileUpload.UploadPrivateSchedule;
            if (publicFile == null || privateFile == null)
            {
                if (publicFile == null)
                {
                    ModelState.AddModelError(
                        $"{nameof(FileUpload)}.{nameof(FileUpload.UploadPublicSchedule)}",
                        "A public schedule file is required.");
                }

                if (privateFile == null)
                {
                    ModelState.AddModelError(
                        $"{nameof(FileUpload)}.{nameof(FileUpload.UploadPrivateSchedule)}",
                        "A private schedule file is required.");
                }

                Schedule = await _context.Schedule.AsNoTracking().ToListAsync();
                return Page();
            }

            var publicScheduleData = await FileHelpers.ProcessFormFile(publicFile, ModelState);

            var privateScheduleData = await FileHelpers.ProcessFormFile(privateFile, ModelState);

            // Perform a second check to catch ProcessFormFile method
            // violations.
            if (!ModelState.IsValid)
            {
                Schedule = await _context.Schedule.AsNoTracking().ToListAsync();
                return Page();
            }

            var schedule = new Schedule()
            {
                PublicSchedule = publicScheduleData,
                PublicScheduleSize = publicFile.Length,
                PrivateSchedule = privateScheduleData,
                PrivateScheduleSize = privateFile.Length,
                Title = FileUpload.Title,
                UploadDT = DateTime.UtcNow
            };

            _context.Schedule.Add(schedule);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
