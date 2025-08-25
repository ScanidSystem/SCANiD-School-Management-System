using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.ViewModels.Generic
{
    public class ExcelImportModel
    {
        [Required(ErrorMessage = "Please select a file to upload")]
        [DataType(DataType.Upload)]
        public IFormFile Attachment { get; set; }
    }
}
