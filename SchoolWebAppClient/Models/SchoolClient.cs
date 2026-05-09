using System.ComponentModel.DataAnnotations;

namespace SchoolWebAppClient.Models;

public class SchoolClient
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Sections { get; set; } = string.Empty;

    [Required]
    public string Director { get; set; } = string.Empty;

    public double Rating { get; set; }

    public string? WebSite { get; set; }
}
