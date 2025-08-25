using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Fees
{
    public class FreeshipRuleScreenViewModel
    {
        public string rule { get; set; }
        public string? header { get; set; }
        public string? account { get; set; }
        public string? category { get; set; }
        public string? percent { get; set; }
        public string? color { get; set; }
    }
}
