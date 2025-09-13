using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Helpers
{
    public class ValuePairModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
    public class ValuePairModelId
    {
        public string? Name { get; set; }
        public int Id { get; set; }
    }
}
