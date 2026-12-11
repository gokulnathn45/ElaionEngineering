namespace ElaionEngineering.Application.DTOs;

public class HealthCheckResponseDto
{
    public string Status { get; set; } = "Healthy";
    public string Service { get; set; } = "Elaion Engineering API";
    public string Version { get; set; } = "1.0.0";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string Environment { get; set; } = string.Empty;
}
