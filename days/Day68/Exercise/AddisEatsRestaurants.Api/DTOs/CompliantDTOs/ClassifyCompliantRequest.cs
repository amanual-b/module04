using System.ComponentModel.DataAnnotations;

namespace AddisEatsRestaurants.Api.DTOs.ComplaintDTOs;

public class ClassifyComplaintRequest
{
    [Required]
    [MinLength(5)]
    [MaxLength(1000)]
    public string Complaint { get; set; } = string.Empty;
}