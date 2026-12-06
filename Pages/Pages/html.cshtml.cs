//--Copyright (c) 2025-2026 Robert A. Howell

using Microsoft.AspNetCore.Mvc.RazorPages;
using RWBDotnetTypeScript.Models;
using TrafficRecord.Data;

namespace RWBDotnetTypeScript.Pages.Pages
{
    internal sealed class htmlModel : PageModel
    {
        private readonly ILogger<htmlModel> _logger;
        private readonly Record _record;

        public htmlModel(ILogger<htmlModel> logger, Record record)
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
