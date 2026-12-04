using System.ComponentModel.DataAnnotations;

namespace FTELMarket.Settings;

public class FlakySettings
{
    [Required]
    [Url]
    public string BaseAddress { get; set; } = string.Empty;
}