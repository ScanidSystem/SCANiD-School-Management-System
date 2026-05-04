using Microsoft.AspNetCore.Mvc.ModelBinding;
using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Exams
{
    [Table("exammaster")]
    public class ExamModel:IEntity
    {
        [Key]
        public int id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        public string examname { get; set; }
        public int examorder { get; set; }
        public int? std { get; set; }
        public string month { get; set; }
        public bool writeen { get; set; }
        public bool oral { get; set; }
        public bool practical { get; set; }
        public bool project { get; set; }
        public bool dailyobservation { get; set; }
        public bool activity { get; set; }
        public bool selfstudy { get; set; }
        public bool summativewriteen { get; set; }
        public bool summativeoral { get; set; }
        public bool other { get; set; }
        public bool unittest { get; set; }
        public bool formativetotal { get; set; }
        public bool summativetotal { get; set; }
        public bool grandtotal { get; set; }
        public bool grade { get; set; }
        public bool average { get; set; }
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
