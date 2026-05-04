using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SMS.Models.Database.Staff
{
    [Table("staffmaster")]
    public class StaffMasterModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? fname { get; set; }

        public int? DesignationId { get; set; }
        public string? designation { get; set; }
        public string? empcode { get; set; }
        public string? std { get; set; }
        public string? div { get; set; }
        public string? isclassteacher { get; set; }
        public string? gender { get; set; }
        public string? dob { get; set; }
        public int? BloodgroupId { get; set; }
        public string? bloodgroup { get; set; }
        public int? CastId { get; set; }
        public string? caste { get; set; }

        public int? ReligionId { get; set; }
        public string? religion { get; set; }

        public int? CategoryId { get; set; }
        public string? category { get; set; }
        public string? address { get; set; }
        public string? pin { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string? AuditKey { get; set; }
        public int? ShiftId { get; set; }
        public string? mobile { get; set; }
        public string? password { get; set; }
        public string? passwordsalt { get; set; }
        public int? roleid { get; set; }
        public string? email { get; set; }
        public string? shiftname { get; set; }
        public string? doa { get; set; }
        public string? photopath { get; set; }
        public string? webphotopath { get; set; }
        public string? cardid { get; set; }
        public string? validfrom { get; set; }
        public string? validto { get; set; }
        public string? subcaste { get; set; }
        public string? contact2 { get; set; }
        public string? retirement { get; set; }
        public string? initials { get; set; }
        public string? dateofjoining { get; set; }
        public string? dateofretirement { get; set; }
        public byte[]? photo { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }

        [NotMapped]
        public string FullName
        {
            get
            {
                // Avoid extra spaces if middle name is null/empty
                return string.Join(" ", new[] { fname,"-",empcode }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
            }
        }
    }
}
