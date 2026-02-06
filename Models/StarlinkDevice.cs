using System;
using System.ComponentModel.DataAnnotations;

namespace StarlinkTrackerJamaica.Models;

/// <summary>
/// Represents a Starlink device installation
/// </summary>
public class StarlinkDevice
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string DeviceId { get; set; } = string.Empty;

    [StringLength(100)]
    public string? SerialNumber { get; set; }

    public DateTime? InstallationDate { get; set; }

    [Required]
    [StringLength(200)]
    public string LocationName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? PhysicalAddress { get; set; }

    [Required]
    [StringLength(50)]
    public string Parish { get; set; } = string.Empty;

    [Required]
    public double Latitude { get; set; }

    [Required]
    public double Longitude { get; set; }

    [Required]
    [StringLength(50)]
    public string LocationType { get; set; } = "Other";

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Active";

    [StringLength(200)]
    public string? ContactPerson { get; set; }

    [StringLength(50)]
    public string? ContactPhone { get; set; }

    [StringLength(1