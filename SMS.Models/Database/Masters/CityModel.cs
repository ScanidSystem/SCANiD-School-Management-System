using Microsoft.AspNetCore.Hosting;
using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Masters
{
    [Table("City")]
    public class CityModel:IEntity
    {
        [Key]
        public int Id { get; set; }
        public string? CityName { get; set; }
        [NotMapped]
        public int? OrgId { get; set; }
        public string? AuditKey { get; set; }
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
       
    }
}
