using Microsoft.AspNetCore.Mvc.ModelBinding;
using SMS.Models.IActiveInterface;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMS.Models.Database.Exams
{
    [Table("exams")]
    public class ExamsMasterModel:IEntity
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        [Required, MaxLength(200)]
        public string examname { get; set; }

        public int? std { get; set; }

        [Required]
        public int examorder { get; set; }

        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [BindNever]
        public string? examcode { get; set; }
    }
}
