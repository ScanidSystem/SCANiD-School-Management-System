using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Users
{
    public class UserViewModel
    {
        public int Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Minimum 3 charachters needed")]
        [MaxLength(40, ErrorMessage = "Maximum 15 charachters allowed")]
        // [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*[0-9])[a-zA-Z0-9]*$", ErrorMessage = "Only aplhanumerice characters allowed")]
        public string username { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Minimum 3 charachters needed")]
        [MaxLength(15, ErrorMessage = "Maximum 15 charachters allowed")]
        // [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*[0-9])[a-zA-Z0-9]*$",ErrorMessage ="Only aplhanumerice characters allowed")]
        public string password { get; set; }
        public string? personname { get; set; }
        public string? contact { get; set; }
        public string? emailid { get; set; }
        [Required]
        public string academicyear { get; set; }
        public List<ValuePairModel>? academicyears { get; set; }
        [Required]
        public string school { get; set; }
        public List<ValuePairModel>? schools { get; set; }
    }


    public class UserLogin
    {
        [Display(Name ="User Id")]
        [Required]
        public required string UserId { get; set; }
        [Display(Name = "Password")]
        [Required]
        public required string Password { get; set; } 
    }



    public class APIRefreshToken
    {
        public string oldtoken { get; set; }
        public string oldrefreshtoken { get; set; }
        public string newtoken { get; set; }
        public string newrefreshtoken {  get; set; }
    }
}
