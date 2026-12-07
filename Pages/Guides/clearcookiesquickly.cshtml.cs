//--Copyright (c) 2025-2026 Robert A. Howell

using Microsoft.AspNetCore.Mvc.RazorPages;
using RWBDotnetTypeScript.Models;
using TrafficRecord.Data;

namespace RWBDotnetTypeScript.Pages.Guides
{
    internal sealed class clearcookiesquicklyModel : PageModel
    {
        private readonly ILogger<clearcookiesquicklyModel> _logger;
        private readonly TrafficRecordQueue _record;

        public clearcookiesquicklyModel(ILogger<clearcookiesquicklyModel> logger, TrafficRecordQueue record)
        {
            _logger = logger;
            _record = record;
        }

        public void OnGet()
        {
            _ = new TrafficRecord.Domain.Models.PageTrafficRecorder(this, _logger, _record, HttpContext);
        }
    };
}
