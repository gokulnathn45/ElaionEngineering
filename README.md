# Elaion Engineering Corporate Portal & Web API

A modern, professional, minimalistic corporate website and decoupled RESTful Web API for **Elaion Engineering**—a process plant engineering consultancy and turnkey industrial execution firm specializing in petroleum re-refining, lube oil blending, transformer oil regeneration, and ASME process equipment.

Built with **ASP.NET Core 8**, adhering strictly to **Clean Architecture** principles, with independent frontend and backend services that operate with **zero initial database dependency** and enquiry collection via **Google Forms connected to Google Sheets**.

---

## Architectural & Design References

This project incorporates architectural, functional, and design constraints from two industrial engineering benchmarks:

1. **Functional & Content Level Reference ([Erdöl Rahmen](https://erdolrahmen.com/))**:
   - **Used Lube Oil Re-Refining Plants**: Thin Film Evaporator (TFE) and Agitated Wiped Film Evaporator (WFE) trains producing high-recovery API Group I and Group II base oils (SN 150, SN 500) without acid/clay sludge.
   - **Automated Lube Oil Blending Plants (LOBP)**: Automated Batch Blending (ABB), in-line blending systems, piggable manifolds, and automated drum/IBC packaging lines.
   - **Transformer Oil Regeneration**: Fullers earth adsorption, high-vacuum degassing, and moisture removal meeting IEC 60296 standards.
   - **Solvent Extraction & Dewaxing**: N-Methyl-2-pyrrolidone (NMP) extraction for aromatics and sulfur reduction.
   - **ASME Process Equipment Fabrication**: Custom design and manufacturing of wiped film evaporators, falling film evaporators, fractional distillation columns, and heat exchangers.
   - **Turnkey EPC Execution**: Complete lifecycle from feedstock characterization and FEED to skid modularization, on-site erection, and commissioning.

2. **Design Constraints & Animation Reference ([Petrofossil](https://www.petrofossil.com/))**:
   - **Midnight Petroleum Palette**: Deep petroleum navy backgrounds (`#08121E` to `#040911`) communicating energy sector authority.
   - **Official Engineering Red Accents**: Brand vermilion/red elements (`#E83B3F` / `#D9252A`) with subtle glowing shadows for proposal CTAs, live radar indicator, and spec highlights.
   - **Steel Slate & Technical Cyan Highlights**: Neutral slate tones (`#586F7D`, `#94A3B8`) and subtle cyan indicators (`#0EA5E9`) for technical specifications and standards badges.
   - **Dual-Strip Top Navigation**: Utility strip displaying direct technical phone, engineering email, working hours, and quality standards (`ASME • API • ISO`), paired with a sticky navigation bar with official logo and interactive `Request Proposal` CTA.
   - **High-Impact Hero Section**: Real refinery plant background layer with dark gradient overlay, pulsing radar status dot, live ease-out KPI counters (`5–150+ TPD Plant Capacity`, `85–95% Recovery`, `Group I/II Standards`, `100% Turnkey EPC Delivery`), and glassmorphic technical scope card.
   - **Turnkey Process Flowchart**: Visual 5-stage sequential execution diagram (`Phase 01` to `Phase 05`) mapping feedstock pretreatment, flash dehydration, WFE distillation, solvent finishing, and blending, connected by an animated fluid pulse pipeline.
   - **Interactive Plant Solution Category Filter**: Instantaneous filtering across plant types (Re-Refining & WFE, LOBP Blending, Transformer Oil, ASME Skid Fabrication) with smooth scale/fade transitions.
   - **Interactive RFQ Pre-Selection**: Clicking "Request Technical Sizing" on any plant card scrolls directly to the RFQ form, selects the relevant technology, and highlights the field with an animated red glow ring.
   - **Hardware-Accelerated Scroll Reveals**: 60fps native `IntersectionObserver` scroll-reveal animations (`.reveal-up`, `.reveal-fade`, `.reveal-left`, `.reveal-right`) across all sections without heavy external animation libraries.

3. **Content Politeness & Conciseness**:
   - Replaced verbose text walls with concise technical bullet points, capacity metrics, and polite professional copy tailored for plant owners, facility developers, and EPC contractors.

4. **Visual Architecture: "Image First, Content Later"**:
   - Following Petrofossil's visual hierarchy, every section features high-resolution industrial photography prominently:
     - **Cards (Plant Solutions, Services, Industries, Capabilities)**: Feature a crisp 16:9 industrial photo header at the top with badge overlays, and technical specifications, features, and action buttons underneath.
     - **About Us**: Split layout featuring a large industrial engineering facility image on the left with an overlaid floating glassmorphic standards badge, and the narrative, mission, and vision on the right.

---

## Visual Asset Library

All photography assets are saved under `src/ElaionEngineering.Web/wwwroot/images/`:

| Visual Asset File | Section / Context | Depiction |
| :--- | :--- | :--- |
| `elaion-refinery-hero.jpg` | Hero Section Backdrop | Real petroleum refinery infrastructure under industrial lighting |
| `plant-rerefining-wfe.jpg` | Plant Solutions: SOL-01 | Used Lube Oil Re-Refining WFE vacuum distillation train & piping |
| `plant-lobp-blending.jpg` | Plant Solutions: SOL-02 | Automated Lube Oil Blending Plant (LOBP) batch kettles & manifold |
| `plant-transformer-oil.jpg` | Plant Solutions: SOL-03 | High-vacuum transformer oil regeneration & degassing skid |
| `plant-solvent-extraction.jpg` | Plant Solutions: SOL-04 | Industrial solvent extraction column & solvent recovery condensers |
| `plant-asme-skid.jpg` | Plant Solutions: SOL-05 | ASME skid fabrication workshop with pressure vessels & heat exchangers |
| `plant-turnkey-epc.jpg` | Plant Solutions: SOL-06 | Twilight dusk commercial photograph of completed turnkey refinery plant |
| `about-engineering-facility.jpg` | About Us Split Layout | Modern glass corporate engineering headquarters & pilot plant facility |
| `service-process-feed.jpg` | Services: Process & FEED | Engineering workstation with 3D CAD piping models & P&ID diagrams |
| `service-automation-plc.jpg` | Services: Automation & PLC | Central DCS/SCADA refinery control room with multi-screen dashboards |
| `industry-refining.jpg` | Industries: Petroleum Refining | Wide sunset aerial of lubricant & fuel refinery distillation complex |
| `industry-recycling.jpg` | Industries: Circular Economy | Clean eco-friendly used oil recycling plant with golden base oil flask |

---

## Table of Contents

1. [Architectural Overview](#architectural-overview)
2. [Technology Stack](#technology-stack)
3. [Solution Structure & Project Responsibilities](#solution-structure--project-responsibilities)
4. [Clean Architecture Dependency Flow](#clean-architecture-dependency-flow)
5. [Prerequisites](#prerequisites)
6. [Getting Started & Build Instructions](#getting-started--build-instructions)
7. [Running the Applications](#running-the-applications)
   - [Running the MVC Website Independently](#running-the-mvc-website-independently)
   - [Running the Web API Independently](#running-the-web-api-independently)
   - [Running Both Concurrently](#running-both-concurrently)
8. [API Endpoints Documentation](#api-endpoints-documentation)
9. [Google Forms & Google Sheets Setup Guide](#google-forms--google-sheets-setup-guide)
10. [Branding & Visual Customization](#branding--visual-customization)
11. [Updating Company Information & Services](#updating-company-information--services)
12. [Configuration Management (Dev vs. Production)](#configuration-management-dev-vs-production)
13. [Testing Suite](#testing-suite)
14. [Future Extensibility Roadmaps](#future-extensibility-roadmaps)
    - [Adding a Relational Database (EF Core)](#adding-a-relational-database-ef-core)
    - [Switching Frontend from Google Forms to Web API](#switching-frontend-from-google-forms-to-web-api)
    - [Connecting a React / Angular / Mobile Frontend](#connecting-a-react--angular--mobile-frontend)
    - [Adding New Endpoints](#adding-new-endpoints)

---

## Architectural Overview

The solution is architected according to **Clean Architecture** principles:

- **Decoupled Presentation & Service Tiers**: The MVC frontend (`ElaionEngineering.Web`) and the REST API (`ElaionEngineering.Api`) are separate runnable projects sharing domain models and application use cases.
- **Zero Database Requirement**: The entire corporate website functions out of the box with zero database installation, no migrations, and no SQL/NoSQL engine required.
- **Independence**: The MVC corporate website does not require the API to be running, and the API does not depend on MVC controllers, Razor views, or frontend models.
- **Pragmatic Design**: Built without unnecessary third-party abstractions (no MediatR, CQRS, or AutoMapper boilerplate where standard C# records and DI provide clean separation).

```
                      ┌────────────────────────┐
                      │   ElaionEngineering    │
                      │       Web (MVC)        │
                      └───────────┬────────────┘
                                  │ (Application Contracts)
                                  ▼
┌────────────────────────┐     ┌────────────────────────┐
│   ElaionEngineering    │────▶│   ElaionEngineering    │
│       Api (REST)       │     │      Application       │
└────────────────────────┘     └───────────┬────────────┘
                                  ▲        │
         (External Integrations)  │        ▼
┌────────────────────────┐        │    ┌────────────────────────┐
│   ElaionEngineering    │────────┘    │   ElaionEngineering    │
│     Infrastructure     │             │         Domain         │
└────────────────────────┘             └────────────────────────┘
```

---

## Technology Stack

### Frontend (`ElaionEngineering.Web`)
- **ASP.NET Core 8 MVC** (Razor Views `.cshtml`)
- **C# 12**
- **Bootstrap 5** (Mobile-first responsive grid)
- **Custom Industrial CSS** (`wwwroot/css/site.css`) featuring Petrofossil petroleum aesthetic
- **Vanilla JavaScript** (`wwwroot/js/site.js`) with responsive scrollspy, auto-selection on RFQ cards, and asynchronous AJAX form dispatch
- **jQuery & jQuery Validation Unobtrusive** for client-side input validation

### Backend (`ElaionEngineering.Api`)
- **ASP.NET Core 8 Web API**
- **C# 12**
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore 6.6.2`)
- **CORS** configured for multi-origin client support (React, Angular, mobile)
- **Centralized Exception Handling Middleware** adhering to RFC 7807 (`application/problem+json`)
- **Structured Logging** using `ILogger<T>`

### Application & Infrastructure
- **Clean Architecture** Class Libraries
- **Dependency Injection** via native Microsoft.Extensions.DependencyInjection
- **HttpClient Factory** for external Google Forms dispatch
- **Strongly Typed Options Pattern** (`IOptions<GoogleFormsOptions>`)

### Testing
- **xUnit**
- **Moq** for unit test doubles
- **Microsoft.AspNetCore.Mvc.Testing** (`WebApplicationFactory`) for full-stack integration tests

---

## Solution Structure & Project Responsibilities

```text
ElaionEngineering/
│
├── ElaionEngineering.sln
│
├── src/
│   ├── ElaionEngineering.Web/                    # Presentation Layer: Corporate Website
│   │   ├── Controllers/                          # HomeController, ContactController
│   │   ├── ViewModels/                           # HomePageViewModel, ContactFormViewModel
│   │   ├── Views/                                # Razor Views & Partial Sections
│   │   │   ├── Home/
│   │   │   │   ├── Index.cshtml                  # Single-page layout orchestrator
│   │   │   │   ├── _HeroSection.cshtml           # Petroleum Hero with KPI counters & refinery backdrop
│   │   │   │   ├── _PlantSolutionsSection.cshtml # Erdol Rahmen turnkey plant cards with image headers
│   │   │   │   ├── _ProcessFlowSection.cshtml    # 5-stage sequential process flowchart with pipeline pulse
│   │   │   │   ├── _ServicesSection.cshtml       # Engineering consultancy services with image headers
│   │   │   │   ├── _IndustriesSection.cshtml     # Target industrial sectors with photography
│   │   │   │   ├── _AboutSection.cshtml          # Split layout with facility image & mission/values
│   │   │   │   ├── _CapabilitiesSection.cshtml   # Representative skid capabilities with image headers
│   │   │   │   ├── _WhyChooseUsSection.cshtml    # Industrial value proposition
│   │   │   │   └── _ContactSection.cshtml        # Technical RFQ proposal form
│   │   │   └── Shared/
│   │   │       ├── _Layout.cshtml                # Root HTML layout with favicon
│   │   │       ├── _Navbar.cshtml                # Dual-strip navigation component
│   │   │       ├── _Logo.cshtml                  # Official transparent brand mark
│   │   │       └── _Footer.cshtml                # Deep petroleum footer with standards
│   │   ├── wwwroot/
│   │   │   ├── css/site.css                      # Petrofossil custom stylesheet
│   │   │   ├── js/site.js                        # Lightweight interactivity & AJAX RFQ
│   │   │   └── images/                           # High-res industrial photography suite
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── ElaionEngineering.Api/                    # Presentation Layer: RESTful Web API
│   │   ├── Controllers/                          # Company, Services, Contact, Health
│   │   ├── Middleware/                           # Centralized Exception Handling
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── ElaionEngineering.Domain/                 # Core Domain Layer
│   │   ├── Entities/                             # PlantSolution, ProcessStep, ContactEnquiry, CompanyProfile
│   │   ├── Enums/                                # ServiceCategory, IndustryType
│   │   └── Common/                               # BaseEntity
│   │
│   ├── ElaionEngineering.Application/            # Application Use Cases & Contracts
│   │   ├── DTOs/                                 # PlantSolutionDto, ProcessStepDto, ContactEnquiryDto, etc.
│   │   ├── Interfaces/                           # ICompanyService, IServiceCatalogService, IContactEnquiryService
│   │   ├── Services/                             # CompanyService, ServiceCatalogService, ContactEnquiryService
│   │   └── Validation/                           # ContactEnquiryValidator
│   │
│   └── ElaionEngineering.Infrastructure/         # External Integrations Layer
│       ├── Configuration/                        # GoogleFormsOptions
│       ├── Integrations/GoogleForms/             # GoogleFormsSubmissionService
│       └── DependencyInjection.cs                # Infrastructure service registration
│
├── tests/
│   ├── ElaionEngineering.UnitTests/              # 43 Unit Tests across all layers
│   │   ├── Api/
│   │   ├── Application/
│   │   ├── Infrastructure/
│   │   └── Web/
│   └── ElaionEngineering.IntegrationTests/       # 8 Integration Tests (Api + Web)
│       ├── ApiIntegrationTests.cs
│       └── WebIntegrationTests.cs
│
├── README.md
└── .gitignore
```

---

## Clean Architecture Dependency Flow

The solution enforces Clean Architecture boundaries:

- **Domain** has no dependencies on other projects.
- **Application** depends solely on Domain.
- **Infrastructure** implements contracts from Application and references Domain.
- **Web & Api** reference Application contracts; Infrastructure implementations are registered exclusively via Dependency Injection (`AddInfrastructure()`).

---

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or compatible .NET 9/10 SDK)
- Any modern web browser (Edge, Chrome, Firefox, Safari)

---

## Getting Started & Build Instructions

1. Clone or navigate to the solution folder:
   ```bash
   cd "D:\New folder\Anas"
   ```

2. Build the solution (use single-process `-m:1` flag on Windows):
   ```bash
   dotnet build ElaionEngineering.sln -m:1
   ```

3. Run the automated tests:
   ```bash
   dotnet test tests/ElaionEngineering.UnitTests/ElaionEngineering.UnitTests.csproj --no-build
   dotnet test tests/ElaionEngineering.IntegrationTests/ElaionEngineering.IntegrationTests.csproj --no-build
   ```

---

## Running the Applications

### Running the MVC Website Independently
```bash
dotnet run --project src/ElaionEngineering.Web/ElaionEngineering.Web.csproj
```
Open your browser and navigate to:
- **Website URL:** `http://localhost:5000` (or `https://localhost:5001`)

### Running the Web API Independently
```bash
dotnet run --project src/ElaionEngineering.Api/ElaionEngineering.Api.csproj
```
Open your browser and navigate to:
- **Swagger Documentation:** `http://localhost:5100/swagger` (or `https://localhost:5101/swagger`)

---

## API Endpoints Documentation

| HTTP Method | Route | Description | Expected Response |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/health` | Service health status check | `200 OK` (`{ "status": "Healthy" }`) |
| `GET` | `/api/company` | Company profile, overview, mission, and vision | `200 OK` |
| `GET` | `/api/company/process-flow` | 5-stage turnkey process plant lifecycle steps | `200 OK` |
| `GET` | `/api/services` | Complete catalog of engineering consultancy services | `200 OK` |
| `GET` | `/api/services/{id}` | Detailed service specifications by identifier | `200 OK` or `404 Not Found` |
| `GET` | `/api/services/plants` | Turnkey industrial plant solutions (Re-Refining, LOBP, etc.) | `200 OK` |
| `GET` | `/api/services/industries` | Target industrial sectors served | `200 OK` |
| `GET` | `/api/services/capabilities` | Representative skid & engineering capability categories | `200 OK` |
| `POST` | `/api/contact` | Submits RFQ enquiry to Google Forms integration | `200 OK` or `400 Bad Request` |

---

## Google Forms & Google Sheets Setup Guide

Because the application avoids storing contact submissions in local files or requiring an initial database, it uses **Google Forms connected to Google Sheets** as a cloud-based enquiry inbox.

### Step 1: Create the Google Form
1. Navigate to [Google Forms](https://forms.google.com) and create a new blank form.
2. Title the form: `Elaion Engineering - Technical RFQ Enquiries`.

### Step 2: Add Form Fields
Add the following fields with their corresponding question types:
1. **Full Name** (Short answer, Required)
2. **Company / Organization** (Short answer, Optional)
3. **Corporate Email** (Short answer, Required)
4. **Phone Number** (Short answer, Optional)
5. **Technology or Service of Interest** (Dropdown or Short answer, Optional)
6. **Estimated Plant Capacity** (Short answer or Dropdown, Optional)
7. **Scope of Work** (Short answer or Dropdown, Optional)
8. **Project Location / Site** (Short answer, Optional)
9. **Project Scope & Requirements** (Paragraph, Required)

### Step 3: Link to Google Sheets
1. In Google Forms, click on the **Responses** tab at the top.
2. Click **Link to Sheets** (the green spreadsheet icon).
3. Select **Create a new spreadsheet** named `Elaion Engineering Inquiries`.
4. Click **Create**. Every submission will automatically appear in this spreadsheet with a timestamp!

### Step 4: Configure `appsettings.json`
Populate your form ID and field entry numbers in `src/ElaionEngineering.Web/appsettings.json` and `src/ElaionEngineering.Api/appsettings.json`:

```json
"GoogleForms": {
  "FormId": "1FAIpQLScABC123xyz_REAL_FORM_ID",
  "FieldEntries": {
    "NameEntryId": "entry.1000000001",
    "CompanyNameEntryId": "entry.1000000002",
    "EmailEntryId": "entry.1000000003",
    "PhoneNumberEntryId": "entry.1000000004",
    "IndustryOrServiceEntryId": "entry.1000000005",
    "PlantCapacityEntryId": "entry.1000000006",
    "ScopeOfWorkEntryId": "entry.1000000007",
    "ProjectLocationEntryId": "entry.1000000008",
    "MessageEntryId": "entry.1000000009"
  }
}
```

If unconfigured, the application gracefully advises visitors and displays a direct fallback link so no inquiry is ever lost.

---

## Branding & Visual Customization

### Brand Palette (CSS Custom Properties)
All brand styling is centralized in `src/ElaionEngineering.Web/wwwroot/css/site.css`:

```css
:root {
  /* Official Brand Red Accents */
  --color-brand-red: #E83B3F;
  --color-brand-red-dark: #D9252A;
  --color-brand-red-subtle: rgba(232, 59, 63, 0.12);
  --color-brand-red-glow: rgba(232, 59, 63, 0.42);

  /* Petroleum Midnight Palette */
  --color-petroleum-950: #040911;
  --color-petroleum-900: #08121E;
  --color-petroleum-850: #0D1929;
  --color-petroleum-800: #122136;

  /* Industrial Slate */
  --color-slate-500: #586F7D;
  --color-slate-400: #94A3B8;
  --color-slate-200: #E2E8F0;
}
```

### Official Brand Logo Integration (3 Format Variations)
The brand identity is encapsulated in `src/ElaionEngineering.Web/Views/Shared/_Logo.cshtml` with support for light, dark, and icon formats:

| Format Asset | Target Context | Dimensions | Transparency |
| :--- | :--- | :--- | :--- |
| `elaion-logo-white.png` | Dark sticky navbar and midnight petroleum footer | 480 &times; 160 px | Transparent PNG |
| `elaion-logo-dark.png` | Light document headers and contrast sections | 449 &times; 160 px | Transparent PNG |
| `elaion-icon-symbol.png` | Monogram symbol, app favicon, mobile badges | 160 &times; 160 px | Transparent PNG |
| `elaion-refinery-hero.jpg` | Industrial refinery plant background in Hero section | 1920 &times; 960 px | High-res JPEG |

To switch logo variants dynamically in any Razor view:
```cshtml
<!-- Dark navbar / footer (default) -->
<partial name="_Logo" />

<!-- Light container -->
<partial name="_Logo" view-data='@new ViewDataDictionary(ViewData) { { "LogoVariant", "dark" } }' />
```

---

## Testing Suite

All 51 automated unit and integration tests verify system behavior:

- **Unit Tests (43 tests)**:
  - `CompanyServiceTests`: Verifies profile generation, core values, 5-step approach, and 5-stage process flow.
  - `ServiceCatalogServiceTests`: Verifies 6 core services, 6 turnkey plant solutions, lookup by ID, 404 behavior, 6 industries, and capabilities.
  - `ContactEnquiryValidatorTests`: Verifies required fields, email syntax regex, plant capacity length, and scope validation.
  - `ContactEnquiryServiceTests`: Verifies input validation aborts and valid dispatches to the integration service.
  - `GoogleFormsSubmissionServiceTests`: Verifies fallback handling, successful HTTP dispatches, and connection resiliency.
  - `Api Controllers (Health, Company, Services, Contact)`: Verifies proper status codes, DTO returns, and 404 responses.
  - `Web ContactController`: Verifies AJAX JSON responses, redirection fallback, and field mapping (`PlantCapacity`, `ScopeOfWork`).

- **Integration Tests (8 tests)**:
  - `ApiIntegrationTests`: Bootstraps real API in-memory and verifies `/api/health`, `/api/company`, `/api/services`, `/api/services/1`, `/api/services/plants`, and `/api/company/process-flow`.
  - `WebIntegrationTests`: Bootstraps MVC website in-memory and verifies `200 OK` HTML rendering containing key headings, plant solutions, process flow, and the RFQ form.

---

## Future Extensibility Roadmaps

### Adding a Relational Database (EF Core)
1. Add `Microsoft.EntityFrameworkCore.SqlServer` or `Npgsql.EntityFrameworkCore.PostgreSQL` to `ElaionEngineering.Infrastructure`.
2. Implement an `ElaionDbContext : DbContext` in Infrastructure.
3. Implement `IContactEnquiryRepository` in Infrastructure, inject it into `ContactEnquiryService` in Application.
4. Neither `Domain` nor `Web` nor `Api` contracts require changes!

### Connecting a React / Angular / Mobile Frontend
The `ElaionEngineering.Api` is decoupled, preconfigured with CORS (`AllowFrontendApp`), and provides full REST endpoints returning RFC 7807 problem details and JSON DTOs for React, Angular, Vue, or Flutter frontends.

---

## License & Intellectual Property

&copy; Elaion Engineering. All rights reserved.  
Turnkey process plant engineering and consultancy platform built with Clean Architecture.
