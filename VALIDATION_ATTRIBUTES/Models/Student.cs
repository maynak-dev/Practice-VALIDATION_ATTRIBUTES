using System.ComponentModel.DataAnnotations;

namespace VALIDATION_ATTRIBUTES.Models
{
    public class Student
    {
        [Required(ErrorMessage ="Name is Must.This is custom error msg")]
        [StringLength(15,MinimumLength =3, ErrorMessage ="Name must be within 3 to 15 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Email is Must")]
        /*[EmailAddress]*/ //Not preferable use RegularExpression instead
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage ="Email Format Is Not Valid")] //'@' is verbative literal
        public string Email { get; set; }

        [Required(ErrorMessage = "Age is Must")]
        [Range(18,33,ErrorMessage ="Age must be within 18 to 33")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Password is Must")]
        [RegularExpression("(?=^.{8,}$)((?=.*\\d)|(?=.*\\W+))(?![.\\n])(?=.*[A-Z])(?=.*[a-z]).*$",ErrorMessage ="Password must contain 8 characters including lowercase,uppercase,numeric and symbol.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is Must")]
        [Compare("Password", ErrorMessage = "Confirm Password must match with Password")]
        public string ConfirmPassword { get; set; }

        [Display(Name="Enter Your Website URL:")]
        [Required(ErrorMessage ="URL is Must")]
        [Url(ErrorMessage = "URL Format Is Not Valid")]
        public string WebsiteUrl { get; set; }
        
        [Required(ErrorMessage = "Phone Number is Must")]
        [RegularExpression(@"^\+?[0-9]{1,3}?[-. ]?\(?[0-9]{1,4}?\)?[-. ]?[0-9]{1,4}[-. ]?[0-9]{1,9}$", ErrorMessage = "Phone Number Format Is Not Valid")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "Address is Must")]
        [MaxLength(100, ErrorMessage = "Address can be upto 100 characters")]
        [MinLength(10, ErrorMessage = "Address must be at least 10 characters long")]
        public string Address { get; set; }

    }
}
