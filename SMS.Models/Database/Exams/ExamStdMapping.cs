using Microsoft.AspNetCore.Mvc.ModelBinding;
using SMS.Models.IActiveInterface;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMS.Models.Database.Exams
{
    [Table("ExamStanderdMapping")]
    public class ExamStdMapping:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int ExamId { get; set; }
        public int StanderdId { get; set; }
        public string? academicyear { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }


    }
}
