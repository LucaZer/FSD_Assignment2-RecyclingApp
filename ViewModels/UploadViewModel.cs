using System.ComponentModel.DataAnnotations;

namespace FSD_Assignment2.ViewModels;

public class UploadViewModel
{
    [Required(ErrorMessage = "Select an image.")]
    public IFormFile? Image { get; set; }
}
