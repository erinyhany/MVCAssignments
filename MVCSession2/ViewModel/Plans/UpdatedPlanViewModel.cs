using System.ComponentModel.DataAnnotations;

namespace MVCSession2.ViewModel.Plans
{
    public class UpdatedPlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;


        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; } = default!;
        
        
        [Required(ErrorMessage = "Duration is required")]
        [Display(Name = "Duration (Days)")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }
        
        
        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Price(EGP)")]
        [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0")  ]
        public decimal Price { get; set; }
    }
}
