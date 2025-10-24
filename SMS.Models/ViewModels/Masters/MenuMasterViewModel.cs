using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Masters
{
    public class MenuMasterViewModel
    {

        public int Id { get; set; }
        public string? AuditKey { get; set; }
        public string? Title { get; set; }
        public string? IconClass { get; set; }
        public string? ActionName { get; set; }
        public string? ControllerName { get; set; }
        public int? ParentId { get; set; }
        public int? DisplayOrder { get; set; }
        public bool isactive { get; set; } = false;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public List<MenuMasterViewModel> Children { get; set; } = new List<MenuMasterViewModel>();

    }
}
