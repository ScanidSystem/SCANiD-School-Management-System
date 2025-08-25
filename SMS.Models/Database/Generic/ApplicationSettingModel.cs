using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Generic
{
    [Table("applicationsettings")]
    public class ApplicationSettingModel
    {
        [Key]
        public int id { get; set; }
        public bool grwithprefix { get; set; }
    }
}
