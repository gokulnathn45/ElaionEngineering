namespace ElaionEngineering.Infrastructure.Configuration;

public class GoogleFormsFieldEntries
{
    public string NameEntryId { get; set; } = string.Empty;
    public string CompanyEntryId { get; set; } = string.Empty;
    public string EmailEntryId { get; set; } = string.Empty;
    public string PhoneEntryId { get; set; } = string.Empty;
    public string IndustryOrServiceEntryId { get; set; } = string.Empty;
    public string PlantCapacityEntryId { get; set; } = string.Empty;
    public string ScopeOfWorkEntryId { get; set; } = string.Empty;
    public string LocationEntryId { get; set; } = string.Empty;
    public string MessageEntryId { get; set; } = string.Empty;
}

public class GoogleFormsOptions
{
    public const string SectionName = "GoogleForms";

    public bool IsEnabled { get; set; } = true;
    public string FormId { get; set; } = string.Empty;
    public string? DirectFormUrl { get; set; }
    public GoogleFormsFieldEntries FieldEntries { get; set; } = new();

    public bool IsConfigured =>
        IsEnabled &&
        !string.IsNullOrWhiteSpace(FormId) &&
        !FormId.Equals("REPLACE_WITH_GOOGLE_FORM_ID", StringComparison.OrdinalIgnoreCase) &&
        !string.IsNullOrWhiteSpace(FieldEntries.NameEntryId);

    public string SubmissionUrl =>
        $"https://docs.google.com/forms/d/e/{FormId}/formResponse";

    public string ViewUrl =>
        !string.IsNullOrWhiteSpace(DirectFormUrl)
            ? DirectFormUrl
            : (!string.IsNullOrWhiteSpace(FormId) ? $"https://docs.google.com/forms/d/e/{FormId}/viewform" : string.Empty);
}
