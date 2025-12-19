using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Web.Website.Controllers;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using umbraco_fundamentals_practice.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;

namespace umbraco_fundamentals_practice.Controllers
{
    public class ContactSurfaceController : SurfaceController
    {
        private readonly ILogger<ContactSurfaceController> _logger;

        public ContactSurfaceController(
            IUmbracoContextAccessor umbracoContextAccessor,
            IUmbracoDatabaseFactory dbFactory,
            ServiceContext serviceContext,
            AppCaches appCaches,
            IProfilingLogger profilingLogger,
            IPublishedUrlProvider publishedUrlProvider,
            ILogger<ContactSurfaceController> logger)
            : base(umbracoContextAccessor, dbFactory, serviceContext, appCaches, profilingLogger, publishedUrlProvider)
        {
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(ContactFormModel model)
        {
            _logger.LogInformation("Contact form received from Email: {Email}", model.Email);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning(
                    "Contact form validation failed. Errors: {@Errors}",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                );

                return CurrentUmbracoPage();
            }

            // Procesamiento exitoso
            _logger.LogInformation("Contact form processed successfully for Email: {Email}", model.Email);

            TempData["ContactSuccess"] = true;
            return RedirectToCurrentUmbracoPage();
        }
    }
}
