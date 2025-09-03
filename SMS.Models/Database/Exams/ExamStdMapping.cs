using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMS.Models.Database.Exams
{
    [Table("ExamStdMapping")]
    public class ExamStdMapping
    {
        [Key]
        public int id { get; set; }

        [Required]
        public int examid { get; set; }

        [Required]
        public int stdid { get; set; }

        [Required]
        [MaxLength(20)]
        public string academicyear { get; set; }

    }
}
