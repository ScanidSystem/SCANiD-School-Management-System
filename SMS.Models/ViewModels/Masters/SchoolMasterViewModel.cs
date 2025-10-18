using Microsoft.AspNetCore.Http;
using SMS.Models.ViewModels.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class SchoolMasterViewModel
    {
        public int id { get; set; }
        [Display(Name = "School Name")]
        [MaxLength(200)]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? schoolname { get; set; }
        [Display(Name = "Short Name")]
        [MaxLength(100)]
        [Required]
        [RegularExpression(RegExpression.OnlyAlphabets, ErrorMessage = RegExpression.OnlyAlphabetsError)]
        public string? shortname { get; set; }
        [Display(Name = "Address")]
        [MaxLength(300)]
        [Required]
        public string? address { get; set; }
        [Display(Name = "City")]
        [MaxLength(100)]
        [Required]
        [RegularExpression(RegExpression.Alphanumeric, ErrorMessage = RegExpression.AlphanumericError)]
        public string? city { get; set; }
        [Display(Name = "Pin")]
        [MaxLength(7)]
        [Required]
        [RegularExpression(RegExpression.pin, ErrorMessage = RegExpression.pinError)]
        public string? pin { get; set; }
        [Display(Name = "State")]
        [Required]
        public string? state { get; set; }
        [Display(Name = "Phone")]
        [MaxLength(10)]
        [Required]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? phone { get; set; }
        [Display(Name = "Mobile")]
        [MaxLength(10)]
        [Required]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? mobile { get; set; }
        [Display(Name = "Email ID")]
        [MaxLength(50)]
        [EmailAddress(ErrorMessage = "Provide valid e-mail address.")]
        [RegularExpression(RegExpression.EmailId, ErrorMessage = RegExpression.EmailIdError)]
        public string? email { get; set; }
        [Display(Name = "Website")]
        [MaxLength(100)]
        public string? webaddress { get; set; }
        public string? weeklyoff1 { get; set; }
        public string? weeklyoff2 { get; set; }
        [Display(Name = "Sender Id")]
        [MaxLength(100,ErrorMessage ="Maximum 10 digit")]
        public string? senderid { get; set; }
        [Display(Name = "School Logo")]
        [MaxLength(250)]
        public string? logopath { get; set; }
        public string? principalsignpath { get; set;}
        [Display(Name = "ID Card Background")]
        [MaxLength(250)]
        public string? cardbackground { get; set; }
        [Display(Name = "SMS Limit")]
        [MaxLength(7)]
        [Required]
        [RegularExpression(RegExpression.Numeric, ErrorMessage = RegExpression.NumericError)]
        public string? smslimit { get; set; }
        [Display(Name = "Scanid Contact")]
        [MaxLength(10)]
        [Required]
        [RegularExpression(RegExpression.PhoneNumber, ErrorMessage = RegExpression.PhoneNumberError)]
        public string? scanidcontact { get; set; }
        [Display(Name = "Scanid Incharge Contact")]
        [MaxLength(50)]
        public string? inchargecontact { get; set; }
        [Display(Name = "Present SMS")]
        public bool presentsms { get; set; }
        public byte[]? photo { get; set; }
        public string? senderemail { get; set; }
        public string? latitude { get; set; }
        public string? longtitude { get; set; }
        public string? schooludise { get; set; }
        public string? academicyear { get; set; }
        [Display(Name = "Birthday SMS")]
        public bool autobirthsms { get; set; }
        [Display(Name = "Enable Whatsapp")]
        public bool enablewhatsapp { get; set; }
        [Display(Name = "Enable Email")]
        public bool enableemail { get; set; }
        //[Display(Name = "Bus No")]
        //public string? busnos { get; set; }
        public string? Whatsapp { get; set; }
        public string? AuditKey { get; set; }
        public bool? isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
       
        public List<ValuePairModel>? states { get; set; }
        public string? weblogopath { get; set; }
        public string? webcardbackgroundpath { get; set; }
        public IFormFile? SchooLogoImage { get; set; }
        public IFormFile? IDCardBackgroundImage { get; set; }
    }
}
