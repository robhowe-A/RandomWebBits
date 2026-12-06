//--Copyright (c) 2025-2026 Robert A. Howell

using Microsoft.AspNetCore.Mvc.RazorPages;
using RWBDotnetTypeScript.Models;
using TrafficRecord.Data;

namespace RWBDotnetTypeScript.Pages.Pages
{
    internal sealed class markupModel : PageModel
    {
        private readonly ILogger<markupModel> _logger;
        private readonly Record _record;

        public markupModel(ILogger<markupModel> logger, Record record)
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
