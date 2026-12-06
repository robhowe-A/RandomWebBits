//--Copyright (c) 2025-2026 Robert A. Howell

using Microsoft.AspNetCore.Mvc.RazorPages;
using TrafficRecord.Data;

namespace RWBDotnetTypeScript.Pages.Pages
{
    internal sealed class _404Model : PageModel
    {
        private readonly ILogger<_404Model> _logger;
        private readonly Record _record;

        public _404Model(ILogger<_404Model> logger, Record record)
        {
            _logger = logger;
            _record = record;
        }

        public void OnGet()
        {
            //_ = new TrafficRecord.Domain.Models.PageTrafficLogging(this, _logger, _record, HttpContext);
        }
    };
}
