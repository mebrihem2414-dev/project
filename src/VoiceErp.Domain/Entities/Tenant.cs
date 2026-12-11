using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class Tenant : Entity
{
    public required string Name { get; set; }
    public string Locale { get; set; } = "ar-EG";
    public string TimeZone { get; set; } = "Africa/Cairo";
    public string Plan { get; set; } = "onprem";
    /// <summary>OnPrem, PrivateCloud or Hybrid. Code is written against the Hybrid boundary.</summary>
    public string DataResidency { get; set; } = "OnPrem";
}
