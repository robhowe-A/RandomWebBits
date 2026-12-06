//--Copyright (c) 2025-2026 Robert A. Howell

using Microsoft.AspNetCore.Mvc.RazorPages;
using RWBDotnetTypeScript.Models;
using TrafficRecord.Data;

namespace RWBDotnetTypeScript.Pages.Pages
{
    internal sealed class drivesModel : PageModel
    {
        private readonly ILogger<drivesModel> _logger;
        private readonly Record _record;

        public drivesModel(ILogger<drivesModel> logger, Record record)
        {
            _logger = logger;
            _record = record;
        }

        public void OnGet()
        {
            _ = new TrafficRecord.Domain.Models.PageTrafficLogging(this, _logger, _record, HttpContext);
        }
    };
}
