using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Menu
{
    [Table("MenuMaster")]
    public class MenuMasterModel:IEntity
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
        public int Id { get; set; }
        public string? AuditKey { get; set; }
        [NotMapped]
        public int? OrgId { get; set; }
        public string? Title { get; set; }
        public string? IconClass { get; set; }
        public string? ActionName { get; set; }
        public string? ControllerName { get; set; }
        public int? ParentId { get; set; }
        public int? DisplayOrder {  get; set; }
        public bool isactive { get; set; } = false;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
