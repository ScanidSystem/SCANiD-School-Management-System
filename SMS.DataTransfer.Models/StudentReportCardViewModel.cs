using SMS.DataTransfer.Models.DataSetXsds.Exams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DataTransfer.Models
{
    public class CollegeStudentReportViewModel
    {
        public string studentname { get; set; }
        public string std { get; set; }
        public string div { get; set; }
        public string grno { get; set; }
        public string rollno { get; set; }
        public string saralid { get; set; }
        public string dob { get; set; }
        public string subject { get; set; }
        public string minmarks { get; set; }
        public string obtained { get; set; }
        public string maxmarks { get; set; }
        public string remark { get; set; }
        public string average { get; set; }
        public string examName { get; set; }
        public string grade { get; set; }
        public string aadharcard { get; set; }
        public string optionalsubject { get; set; }
        public Std9dataset dsmarks { get; set; }
        public string strength { get; set; }
        public string schoolname { get; set; }
        public string udise { get; set; }
        public string outoftotalmax { get; set; }
        public string outoftotalmin { get; set; }
        public string academicyear { get; set; }
        public int totalobt { get; set; }
        public string reopendt { get; set; }
        public string reopentime { get; set; }

    }

    public class StudentReportCardViewModel
    {
        public string studentname {  get; set; }
        public string grno { get; set; }
        public string rollno { get; set; }    
        public string std {  get; set; }
        public string div { get; set; }
        public string saralid { get; set; }
        public string optionalsubject { get; set; }
        public string dob { get; set; }
        public string caste { get; set; }
        public string aadhar { get; set; }
        public string age { get; set; }
        public string schoolname { get; set; }
        public string udise { get; set; }
        public string academicyear { get; set; }
        public string attendance { get; set; }
        public string teachername { get; set; }
        public string principalname { get; set; }

        public string reexamdt {  get; set; }
        public string reexamtime { get; set; }
        public string reopendate { get; set; }
        public string reopentime { get; set; }
        public string leavedate { get; set; }
        public string leavetime { get; set; }

        public string sem1obt { get; set; }
        public string sem2obt { get; set; }
        public string minmarks { get; set; }
        public string maxmarks { get; set; }
        public string Obtained { get; set; }
        public int total {  get; set; }
        public int totalobt { get; set; }
        public int totalgracemrks { get; set; }
        public string finalremark { get; set; }

        public string examname { get; set; }
        public int eng { get; set; }
        public int marathi { get; set; }
        public int hindi { get; set; }
        public int maths { get; set; }
        public int science { get; set; }
        public int socstudy { get; set; }
        public int art { get; set; }
        public int we { get; set; }
        public int pt { get; set; }
        public int evs { get; set; }
        public double percent { get; set; }    
        public StudentDs studentds { get; set; }
        public Std9dataset dsmarks { get; set; }
        public FinalExamdataset dsfinalmarks { get; set; }

        public int totalmax {  get; set; }
        public int totalmin { get; set; } 
        public int totalsem1 { get; set; }
        public int totalsem2 { get; set; }
        public double totalavg { get; set; }

        public string subject { get; set; }
        public string remark { get; set; }
         public string average { get; set; }
        public string grade { get; set; }

        public string engmrks { get; set; }
        public string marathimrks { get; set; }
        public string hindimrks { get; set; }
        public string mathsmrks { get; set; }
        public string sciencemrks { get; set; }
        public string socstudymrks { get; set; }
        public string artmrks { get; set; }
        public string wemrks { get; set; }
        public string ptmrks { get; set; }
        public string evsmrks { get; set; }

        public string engname { get; set; }
        public string marathiname { get; set; }
        public string hindiname { get; set; }
        public string mathsname { get; set; }
        public string sciencename { get; set; }
        public string socstudyname { get; set; }
        public string artname { get; set; }
        public string wename { get; set; }
        public string ptname { get; set; }
        public string evsname { get; set; }

        public int eng2 { get; set; }
        public int marathi2 { get; set; }
        public int hindi2 { get; set; }
        public int maths2 { get; set; }
        public int science2 { get; set; }
        public int socstudy2 { get; set; }
        public int evs2 { get; set; }
        public int art2 { get; set; }
        public int we2 { get; set; }
        public int pt2 { get; set; }

        public string engmrks2 { get; set; }
        public string marathimrks2 { get; set; }
        public string hindimrks2 { get; set; }
        public string mathsmrks2 { get; set; }
        public string sciencemrks2 { get; set; }
        public string socstudymrks2 { get; set; }
        public string artmrks2 { get; set; }
        public string wemrks2 { get; set; }
        public string ptmrks2 { get; set; }
        public string evsmrks2 { get; set; }

        public string eng_gracemrk { get; set; }
        public string marathi_gracemrk { get; set; }
        public string hindi_gracemrk { get; set; }
        public string maths_gracemrk { get; set; }
        public string science_gracemrk { get; set; }
        public string socstudy_gracemrk { get; set; }
        public string evs_gracemrk { get; set; }

        public int total_eng2 { get; set; }
        public int total_marathi2 { get; set; }
        public int total_hindi2 { get; set; }
        public int total_maths2 { get; set; }
        public int total_science2 { get; set; }
        public int total_socstudy2 { get; set; }
        public int total_evs2 { get; set; }

        public string eng_remrk { get; set; }
        public string marathi_remrk { get; set; }
        public string hindi_remrk { get; set; }
        public string maths_remrk { get; set; }
        public string science_remrk { get; set; }
        public string socstudy_remrk { get; set; }
        public string evs_remrk { get; set; }
    }
}
