using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.SearchModels
{
    public class PTASearchModel
    {
        public string? parentname { get; set; }
        public string? mobile { get; set; }
        public int? section { get; set; }
        public int? std { get; set; }
        public int? div { get; set; }
        public SqlDbType OrgId { get; set; }
    }
}
