using System.Diagnostics;
using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElaionEngineering.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICompanyService _companyService;
    private readonly IServiceCatalogService _catalogService;
    private readonly IContactEnquiryService _contactService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        ICompanyService companyService,
        IServiceCatalogService catalogService,
        IContactEnquiryService contactService,
        ILogger<HomeController> logger)
    {
        _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
        _catalogService = catalogService ?? throw new ArgumentNullException(nameof(catalogService));
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Rendering Elaion Engineering home page");

        var companyTask = _companyService.GetCompanyProfileAsync(cancellationToken);
        var plantsTask = _catalogService.GetPlantSolutionsAsync(cancellationToken);
        var processStepsTask = _companyService.GetProcessStepsAsync(cancellationToken);
        var servicesTask = _catalogService.GetAllServicesAsync(cancellationToken);
        var industriesTask = _catalogService.GetIndustriesAsync(cancellationToken);
        var capabilitiesTask = _catalogService.GetProjectCapabilitiesAsync(cancellationToken);

        await Task.WhenAll(companyTask, plantsTask, processStepsTask, servicesTask, industriesTask, capabilitiesTask);

        var viewModel = new HomePageViewModel
        {
            Company = await companyTask,
            PlantSolutions = await plantsTask,
            ProcessSteps = await processStepsTask,
            Services = await servicesTask,
            Industries = await industriesTask,
            Capabilities = await capabilitiesTask,
            ContactForm = new ContactFormViewModel(),
            GoogleFormsDirectUrl = _contactService.GetDirectFormUrl(),
            SubmissionStatusMessage = TempData["SubmissionMessage"] as string,
            IsSubmissionSuccessful = TempData["SubmissionSuccess"] as bool? ?? false
        };

        return View(viewModel);
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
