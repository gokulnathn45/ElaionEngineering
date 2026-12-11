using ElaionEngineering.Application.DTOs;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Web.Controllers;

public class ContactController : Controller
{
    private readonly IContactEnquiryService _contactService;
    private readonly ILogger<ContactController> _logger;

    public ContactController(IContactEnquiryService contactService, ILogger<ContactController> logger)
    {
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(ContactFormViewModel model, CancellationToken cancellationToken)
    {
        var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                     Request.Headers["Accept"].ToString().Contains("application/json");

        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (isAjax)
            {
                return Json(new
                {
                    success = false,
                    message = "Please review and correct the errors indicated on the form.",
                    errors
                });
            }

            TempData["SubmissionMessage"] = "Please review the form errors and try again.";
            TempData["SubmissionSuccess"] = false;
            return RedirectToAction("Index", "Home", null, "contact");
        }

        var enquiryDto = new ContactEnquiryDto
        {
            Name = model.Name,
            CompanyName = model.CompanyName,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            IndustryOrService = model.IndustryOrService,
            PlantCapacity = model.PlantCapacity,
            ScopeOfWork = model.ScopeOfWork,
            ProjectLocation = model.ProjectLocation,
            Message = model.Message
        };

        var result = await _contactService.ProcessEnquiryAsync(enquiryDto, cancellationToken);

        if (isAjax)
        {
            return Json(new
            {
                success = result.Success,
                message = result.Message,
                errors = result.ValidationErrors,
                fallbackUrl = result.FallbackUrl,
                requiresFallback = result.RequiresFallbackRedirect
            });
        }

        TempData["SubmissionMessage"] = result.Message;
        TempData["SubmissionSuccess"] = result.Success;

        return RedirectToAction("Index", "Home", null, "contact");
    }
}
