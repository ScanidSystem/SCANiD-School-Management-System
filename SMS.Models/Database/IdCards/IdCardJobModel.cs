using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.IdCards
{
    [Table("idcardjobdetails")]
    public class IdCardJobModel
    {
        [Key]
        public int id { get; set; }
        public int studentid { get; set; }
        public string? jobname { get; set; }
        public string? jobtype { get; set; }
        public string? comment { get; set; }
        public string? academicyear { get; set; }
        public string? createdby { get; set; }
        public DateTime createdon { get; set; }
    }
}
