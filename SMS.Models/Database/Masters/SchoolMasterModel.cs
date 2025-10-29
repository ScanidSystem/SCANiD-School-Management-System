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
    [Table("SchoolMaster")]
    public class SchoolMasterModel:IEntity
    {
        [Key]
        public int Id { get; set; }
        public string? AuditKey { get; set; }
        public string? schoolname { get; set; }
        public string? shortname { get; set; }
        public string? address { get; set; }
        public string? city { get; set; }
        public string? pin { get; set; }
        public string? state { get; set; }
        public string? phone { get; set; }
        public string? mobile { get; set; }
        public string? email { get; set; }
        public string? webaddress { get; set; }
        public string? weeklyoff1 { get; set; }
        public string? weeklyoff2 { get; set; }
        public string? senderid { get; set; }
        public string? principalsignpath { get; set; }
        public string? cardbackground { get; set; }
        public string? logopath { get; set; }
        public string? smslimit { get; set; }
        public string? scanidcontact { get; set; }
        public string? inchargecontact { get; set; }
        public bool? presentsms { get; set; }
        public byte[]? photo { get; set; }
        public string? senderemail { get; set; }
        public string? latitude { get; set; }
        public string? longtitude { get; set; }
        public string? schooludise { get; set; }
        public string? academicyear { get; set; }
        public bool? autobirthsms { get; set; }
        public bool? enablewhatsapp { get; set; }
        public bool? enableemail { get; set; }
        public string? Whatsapp { get; set; }
        public bool isactive { get; set; } = true;
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
        public int? OrgId { get; set; }
    }

}
