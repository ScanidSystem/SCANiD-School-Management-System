using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Database.Student
{
    [Table("studentmaster")]
    public class StudentModel:IEntity
    {
        [Key]
        public int Id { get; set; }
        public string? AuditKey { get; set; }
        public int? OrgId { get; set; }
        public string? studentid { get; set; }
        public string? fname { get; set; }
        public string? mname { get; set; }
        public string? lname { get; set; }
        public int? StandardId { get; set; }
        public string std { get; set; }
        public int? DivisionId { get; set; }
        public string div { get; set; }
        public string rollno { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string? grno { get; set; }
        public string? gender { get; set; }
        public string? dob { get; set; }
        public int? BloodgroupId { get; set; }
        public string? bloodgroup { get; set; }
        public int? AdminssionTypeId { get; set; }
        public int? CastId { get; set; }
        public int? SubCastId { get; set; }
        public string? caste { get; set; }
        public int? ReligionId { get; set; }
        public string? religion { get; set; }
        public int? CategoryId { get; set; }
        public string? category { get; set; }

        public string? address { get; set; }
        public string? pin { get; set; }
        public string? fathername { get; set; }
        public string? mothername { get; set; }
        public string? mobile { get; set; }
        public string? email { get; set; }

        public int? ShiftId { get; set; }
        public string? shiftname { get; set; }
        public string? doa { get; set; }
        public string? photopath { get; set; }
        public string? cardid { get; set; }

        public string? validfrom { get; set; }
        public string? validto { get; set; }
        public bool? sms { get; set; }
        public bool? whatsapp { get; set; }
        public string? fullname { get; set; }
        public string? subcaste { get; set; }
        public string? contact2 { get; set; }
        public byte[]? photo { get; set; }
        public string? ispromoted { get; set; }
        public string? saralid { get; set; }

        public string? aadharcard { get; set; }
        public string? bankname { get; set; }
        public string? bankacc { get; set; }
        public string? cid { get; set; }
        public string? fingerid { get; set; }
        public string? freeshiptype { get; set; }
        public string? status { get; set; }
        public string? otp { get; set; }
        public string? admissiontype { get; set; }
        public string? subjects { get; set; }

        public string? placeofbirth { get; set; }
        public string? birthtaluka { get; set; }
        public int? BirthCountryId { get; set; }
        public int? BirthStateId { get; set; }
        public string? birthdistrict { get; set; }
        public string? birthstate { get; set; }
        public string? birthcountry { get; set; }
        public string? mothertongue { get; set; }
        public string? nationality { get; set; }
        public string? lastschool { get; set; }
        public string? progress { get; set; }
        public string? dateofleaving { get; set; }
        public string? reasonforleaving { get; set; }
        public string? lcno { get; set; }
        public string? conduct { get; set; }
        public string? remark { get; set; }
        public int? HouseId { get; set; };
        public string? dobwords { get; set; }
        public string? admissionstd { get; set; }
        public string? accountname { get; set; }
        public string? iqld { get; set; }
        public int? schoolsectionId { get; set; }
        public string? schoolsection { get; set; }
        public string? leftstatus { get; set; }
        public string? academicyear { get; set; }
        public string? stdstudying { get; set; }
        public string? house { get; set; }
        public string? feesinstallment { get; set; }
        public string? digitaluniform { get; set; }
        public string? digitalnotebook { get; set; }
        public string? childtracker { get; set; }
        public string? entrydate { get; set; }
        public string? libraryid { get; set; }
        public string? uniformid { get; set; }
        public string? stdstudyinginwords { get; set; }
        public string? webphotopath { get; set; }
        public bool? isfourthchild { get; set; }
        public bool isactive { get; set; }
        public DateTime? createdon { get; set; }
        public string? createdby { get; set; }
        public DateTime? lastupdatedon { get; set; }
        public string? lastupdatedby { get; set; }
    }
}
