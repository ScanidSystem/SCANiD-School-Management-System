using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Certificates
{
    [Table("Bonafide")]
    public class BonafideModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? serialno { get; set; }
        public string? cardid { get; set; }
        public string? grno { get; set; }
        public string? lname { get; set; }
        public string? fname { get; set; }
        public string? mname { get; set; }
        public string? mothername { get; set; }
        public string? religion { get; set; }
        public string? caste { get; set; }
        public string? subcaste { get; set; }
        public string? nationality { get; set; }
        public string? dob { get; set; }
        public string? placeofbirth { get; set; }
        //public string? academic { get; set; }
        public string? saralid { get; set; }
        public string? aadharcard { get; set; }
        public string? issuedate { get; set; }
        public string? shiftname { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? photopath { get; set; }
        public string? accountname { get; set; }
        public string? fullname { get; set; }
        public string? dobwords { get; set; }
        public string? academicyear { get; set; }
        public string? remark { get; set; }
        public string? admissionstd { get; set; }
        public string? IQLD { get; set; }
        
        public string? schoolsection { get; set; }
        public string? leftstatus { get; set; }
        public string? doa { get; set; }
        public string? category { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
      
    }
}
