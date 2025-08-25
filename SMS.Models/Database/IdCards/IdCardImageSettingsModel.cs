using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.IdCards
{
    [Table("idcardimagesettings")]
    public class IdCardImageSettingsModel
    {
        [Key]
        public int id { get; set; }
        public string? prefix { get; set; }
        public string? imageextension { get; set; }
        public bool? isactive { get; set; }
        public string? createdby { get; set; }
        public DateTime? createdon { get; set; }
        public string? lastupdatedby { get; set; }
        public DateTime? lastupdatedon { get; set; }
    }
}
