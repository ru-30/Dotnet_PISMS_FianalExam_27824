using System.ComponentModel.DataAnnotations;

namespace PISMS_Project.ViewModels;

public class InsurerFormViewModel
{
    public int InsurerId { get; set; }
    [Required, StringLength(150)] public string InsurerName { get; set; } = string.Empty;
    [Range(0, 100)] public int CoveragePercentage { get; set; }
    public bool IsActive { get; set; } = true;
}
