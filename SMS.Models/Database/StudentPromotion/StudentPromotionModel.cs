using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.StudentPromotion
{
    [Table("studentpromotion")]
    public class StudentPromotionModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string c_rollno { get; set; }
        public string c_grno { get; set; }
        public string c_studentname { get; set; }
        public string c_std { get; set; }
        public string c_div { get; set; }
        public string c_academicyear { get; set; }
        public string c_section { get; set; }
        public string c_admissiontype { get; set; }
        public string c_subject { get; set; }
        public string n_academicyear { get; set; }
        public string n_std { get; set; }
        public string n_div { get; set; }
        public string n_grno { get; set; }
        public string n_studentname { get; set; }
        public string n_section { get; set; }
        public string n_admissiontype { get; set; }
        public string n_subject { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public bool isactive { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
    }
}
