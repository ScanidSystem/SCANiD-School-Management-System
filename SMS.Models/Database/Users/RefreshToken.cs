using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Users
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? TokenId { get; set; }
        public DateTime? Createon { get; set; }
        public string? RefreshUserToken { get; set; }

    }
}
