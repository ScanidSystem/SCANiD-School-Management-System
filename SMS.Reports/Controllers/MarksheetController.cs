using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using iTextSharp.text.pdf.parser;
using SMS.DataTransfer.Models;
using SMS.Reports.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static SAPBusinessObjects.WPF.Viewer.DBLogon;
using static System.Net.Mime.MediaTypeNames;


namespace SMS.Reports.Controllers
{
    public class MarksheetController : ApiController
    {
        [HttpPost]
        [Route("Marksheet/CollageFinalExamResult")]
        public string CollageFinalExamResult(CollegeStudentReportViewModel model)
        {
            string base64Pdf = GetCollageFinalExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/Sdt9FinalExamResult")]
        public string Sdt9FinalExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetSdt9FinalExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/Std9ExamResult")]
        public string Std9ExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetStd9ExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }


        [HttpPost]
        [Route("Marksheet/Sdt8FinalExamResult")]
        public ApiResponseModel Sdt8FinalExamResult(StudentReportCardViewModel model)
        {
            return GetSdt8FinalExamResult(model);
        }

        [HttpPost]
        [Route("Marksheet/Std8ExamResult")]
        public string Std8ExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetStd8ExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/Std5ExamResult")]
        public string Std5ExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetStd5ExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/Sdt5FinalExamResult")]
        public string Sdt5FinalExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetSdt5FinalExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/ExamResult")]
        public string ExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("Marksheet/FinalExamResult")]
        public string FinalExamResult(StudentReportCardViewModel model)
        {
            string base64Pdf = GetFinalExamResult(model);
            if (base64Pdf != null)
            {
                return base64Pdf;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetCollageFinalExamResult(CollegeStudentReportViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReportXIComm.rpt"));
                report.SetDataSource(model.dsmarks.Tables[0]);

                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("udiseno", model.udise);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("totalmax", model.outoftotalmax);
                report.SetParameterValue("totalmin", model.outoftotalmin);
                report.SetParameterValue("totalobt", model.totalobt.ToString());
                report.SetParameterValue("strength", model.strength);
                report.SetParameterValue("reopendate", model.reopendt);
                report.SetParameterValue("reopentime", model.reopentime);
                report.SetParameterValue("isreexam", "");

                string path = "\\Reports_Files\\Marksheet\\Marksheet_CollageFinalExamResult_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }


        private string GetSdt9FinalExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\FinalMarksheetReport9.rpt"));
                report.SetDataSource(model.dsfinalmarks.Tables[0]);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("udiseno", model.udise);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("totalmax", model.totalmax.ToString());
                report.SetParameterValue("totalsem1", model.totalsem1.ToString());
                report.SetParameterValue("totalsem2", model.totalsem2.ToString());
                report.SetParameterValue("totalavg", model.totalavg.ToString("0"));

                report.SetParameterValue("attendance", (!string.IsNullOrEmpty(model.attendance)) ? model.attendance : string.Empty);
                report.SetParameterValue("reopendate", (!string.IsNullOrEmpty(model.reopendate)) ? model.reopendate : string.Empty);
                report.SetParameterValue("reopentime", (!string.IsNullOrEmpty(model.reopentime)) ? model.reopentime : string.Empty);
                report.SetParameterValue("leavedate", (!string.IsNullOrEmpty(model.leavedate)) ? model.leavedate : string.Empty);
                report.SetParameterValue("leavetime", (!string.IsNullOrEmpty(model.leavetime)) ? model.leavetime : string.Empty);
                report.SetParameterValue("isreexam", "");

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Sdt9FinalExamResult_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetStd9ExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport9.rpt"));

                report.SetDataSource(model.dsmarks.Tables[0]);
                report.SetParameterValue("schoolname", model.schoolname);
                report.SetParameterValue("udiseno", model.udise);
                report.SetParameterValue("academicyear", model.academicyear);
                report.SetParameterValue("totalmax", model.totalmax.ToString());
                report.SetParameterValue("totalmin", model.totalmin.ToString());
                report.SetParameterValue("totalobt", model.totalobt.ToString());

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Std9ExamResult_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetStd8ExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport8.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);
                report.SetParameterValue("engmrks", (!string.IsNullOrEmpty(model.engmrks) ? model.engmrks : string.Empty));
                report.SetParameterValue("marathimrks", (!string.IsNullOrEmpty(model.marathimrks) ? model.marathimrks : string.Empty));
                report.SetParameterValue("hindimrks", (!string.IsNullOrEmpty(model.hindimrks) ? model.hindimrks : string.Empty));
                report.SetParameterValue("mathsmrks", (!string.IsNullOrEmpty(model.mathsmrks) ? model.mathsmrks : string.Empty));
                report.SetParameterValue("sciencemrks", (!string.IsNullOrEmpty(model.sciencemrks) ? model.sciencemrks : string.Empty));
                report.SetParameterValue("socstudymrks", (!string.IsNullOrEmpty(model.socstudymrks) ? model.socstudymrks : string.Empty));
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks) ? model.artmrks : string.Empty));
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks) ? model.wemrks : string.Empty));
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks) ? model.ptmrks : string.Empty));

                report.SetParameterValue("percentage", model.percent.ToString("0.00"));

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Std8Exam_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private ApiResponseModel GetSdt8FinalExamResult(StudentReportCardViewModel model)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport8Final_NEW.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);

                report.SetParameterValue("engmrks", model.eng2);
                report.SetParameterValue("marathimrks", model.marathi2);
                report.SetParameterValue("hindimrks", model.hindi2);
                report.SetParameterValue("mathsmrks", model.maths2);
                report.SetParameterValue("sciencemrks", model.science2);
                report.SetParameterValue("socstudymrks", model.socstudy2);
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks2)) ? model.artmrks2 : string.Empty);
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks2)) ? model.wemrks2 : string.Empty);
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks2)) ? model.ptmrks2 : string.Empty);
                report.SetParameterValue("totalobt", model.totalobt.ToString());

                report.SetParameterValue("eng_gracemrk", (string.IsNullOrEmpty(model.eng_gracemrk) || model.eng_gracemrk == "0") ? " " : model.eng_gracemrk);
                report.SetParameterValue("marathi_gracemrk", (string.IsNullOrEmpty(model.marathi_gracemrk) || model.marathi_gracemrk == "0") ? " " : model.marathi_gracemrk);
                report.SetParameterValue("hindi_gracemrk", (string.IsNullOrEmpty(model.hindi_gracemrk) || model.hindi_gracemrk == "0") ? " " : model.hindi_gracemrk);
                report.SetParameterValue("maths_gracemrk", (string.IsNullOrEmpty(model.maths_gracemrk) || model.maths_gracemrk == "0") ? " " : model.maths_gracemrk);
                report.SetParameterValue("science_gracemrk", (string.IsNullOrEmpty(model.science_gracemrk) || model.science_gracemrk == "0") ? " " : model.science_gracemrk);
                report.SetParameterValue("socstudy_gracemrk", (string.IsNullOrEmpty(model.socstudy_gracemrk) || model.socstudy_gracemrk == "0") ? " " : model.socstudy_gracemrk);
                report.SetParameterValue("total_gracemrks", model.totalgracemrks == 0 ? " " : model.totalgracemrks.ToString());

                report.SetParameterValue("eng_remrk", (!string.IsNullOrEmpty(model.eng_remrk)) ? model.eng_remrk : string.Empty);
                report.SetParameterValue("marathi_remrk", (!string.IsNullOrEmpty(model.marathi_remrk)) ? model.marathi_remrk : string.Empty);
                report.SetParameterValue("hindi_remrk", (!string.IsNullOrEmpty(model.hindi_remrk)) ? model.hindi_remrk : string.Empty);
                report.SetParameterValue("maths_remrk", (!string.IsNullOrEmpty(model.maths_remrk)) ? model.maths_remrk : string.Empty);
                report.SetParameterValue("science_remrk", (!string.IsNullOrEmpty(model.science_remrk)) ? model.science_remrk : string.Empty);
                report.SetParameterValue("socstudy_remrk", (!string.IsNullOrEmpty(model.socstudy_remrk)) ? model.socstudy_remrk : string.Empty);

                report.SetParameterValue("totalmarks", model.total.ToString());
                report.SetParameterValue("avgpercentage", model.percent.ToString("0.00"));

                report.SetParameterValue("reopendate", (!string.IsNullOrEmpty(model.reopendate)) ? model.reopendate : string.Empty);
                report.SetParameterValue("reopentime", (!string.IsNullOrEmpty(model.reopentime)) ? model.reopentime : string.Empty);
                report.SetParameterValue("leavedate", (!string.IsNullOrEmpty(model.leavedate)) ? model.leavedate : string.Empty);
                report.SetParameterValue("leavetime", (!string.IsNullOrEmpty(model.leavetime)) ? model.leavetime : string.Empty);
                report.SetParameterValue("isreexam", "");
                report.SetParameterValue("present", (!string.IsNullOrEmpty(model.attendance)) ? model.attendance : string.Empty);
                report.SetParameterValue("finalremark", (!string.IsNullOrEmpty(model.finalremark)) ? model.finalremark : string.Empty);
                report.SetParameterValue("examtype", "ANNUAL RESULT");

                report.SetParameterValue("teachername", (!string.IsNullOrEmpty(model.teachername)) ? model.teachername : string.Empty);
                report.SetParameterValue("hm_name", (!string.IsNullOrEmpty(model.principalname)) ? model.principalname : string.Empty);

                if (model.finalremark.ToLower().Equals(ResultRemarkLookup.Pass))
                {
                    report.SetParameterValue("passremark", "Congratulations! You have moved to the next class.");
                    report.SetParameterValue("reexamdttime", "");
                }
                else
                {
                    report.SetParameterValue("passremark", " ");
                    report.SetParameterValue("reexamdttime", "on " + model.reexamdt + " at " + model.reexamtime);
                }

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Sdt8FinalExam_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return new ApiResponseModel { status = true, message = path };
            }
            catch (Exception ex)
            {
                //string docPath = "\\Reports_Files\\Marksheet\\";
                //File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return new ApiResponseModel { status = false, message = ex.Message };
            }
        }

        private string GetSdt5FinalExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport1to7Final_NEW.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);

                report.SetParameterValue("engmrks", model.eng2);
                report.SetParameterValue("marathimrks", model.marathi2);
                report.SetParameterValue("hindimrks", model.hindi2);
                report.SetParameterValue("mathsmrks", model.maths2);
                report.SetParameterValue("evsmrks", model.evs2);
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks2)) ? model.artmrks2 : string.Empty);
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks2)) ? model.wemrks2 : string.Empty);
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks2)) ? model.ptmrks2 : string.Empty);
                report.SetParameterValue("totalobt", model.totalobt.ToString());

                report.SetParameterValue("eng_gracemrk", model.eng_gracemrk == "0" ? " " : model.eng_gracemrk);
                report.SetParameterValue("marathi_gracemrk", model.marathi_gracemrk == "0" ? " " : model.marathi_gracemrk);
                report.SetParameterValue("hindi_gracemrk", model.hindi_gracemrk == "0" ? " " : model.hindi_gracemrk);
                report.SetParameterValue("maths_gracemrk", model.maths_gracemrk == "0" ? " " : model.maths_gracemrk);
                report.SetParameterValue("evs_gracemrk", model.evs_gracemrk == "0" ? " " : model.evs_gracemrk);
                report.SetParameterValue("total_gracemrks", model.totalgracemrks == 0 ? " " : model.totalgracemrks.ToString());

                report.SetParameterValue("eng_remrk", model.eng_remrk);
                report.SetParameterValue("marathi_remrk", model.marathi_remrk);
                report.SetParameterValue("hindi_remrk", model.hindi_remrk);
                report.SetParameterValue("maths_remrk", model.maths_remrk);
                report.SetParameterValue("evs_remrk", model.evs_remrk);

                report.SetParameterValue("totalmarks", model.total.ToString());
                report.SetParameterValue("avgpercentage", model.percent.ToString("0.00"));

                report.SetParameterValue("reopendate", (!string.IsNullOrEmpty(model.reopendate)) ? model.reopendate : string.Empty);
                report.SetParameterValue("reopentime", (!string.IsNullOrEmpty(model.reopentime)) ? model.reopentime : string.Empty);
                report.SetParameterValue("leavedate", (!string.IsNullOrEmpty(model.leavedate)) ? model.leavedate : string.Empty);
                report.SetParameterValue("leavetime", (!string.IsNullOrEmpty(model.leavetime)) ? model.leavetime : string.Empty);
                report.SetParameterValue("isreexam", "");
                report.SetParameterValue("present", (!string.IsNullOrEmpty(model.attendance)) ? model.attendance : string.Empty);
                report.SetParameterValue("finalremark", (!string.IsNullOrEmpty(model.finalremark)) ? model.finalremark : string.Empty);
                report.SetParameterValue("examtype", "ANNUAL RESULT");

                report.SetParameterValue("teachername", (!string.IsNullOrEmpty(model.teachername)) ? model.teachername : string.Empty);
                report.SetParameterValue("hm_name", (!string.IsNullOrEmpty(model.principalname)) ? model.principalname : string.Empty);

                if (model.finalremark.ToLower().Equals(ResultRemarkLookup.Pass))
                {
                    report.SetParameterValue("passremark", "Congratulations! You have moved to the next class.");
                    report.SetParameterValue("reexamdttime", "");
                }
                else
                {
                    report.SetParameterValue("passremark", " ");
                    report.SetParameterValue("reexamdttime", "on " + model.reexamdt + " at " + model.reexamtime);
                }

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Sdt5FinalExam_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetStd5ExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport1to7.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);
                report.SetParameterValue("engmrks", (!string.IsNullOrEmpty(model.engmrks) ? model.engmrks : string.Empty));
                report.SetParameterValue("marathimrks", (!string.IsNullOrEmpty(model.marathimrks) ? model.marathimrks : string.Empty));
                report.SetParameterValue("hindimrks", (!string.IsNullOrEmpty(model.hindimrks) ? model.hindimrks : string.Empty));
                report.SetParameterValue("mathsmrks", (!string.IsNullOrEmpty(model.mathsmrks) ? model.mathsmrks : string.Empty));
                report.SetParameterValue("sciencemrks", (!string.IsNullOrEmpty(model.sciencemrks) ? model.sciencemrks : string.Empty));
                report.SetParameterValue("socstudymrks", (!string.IsNullOrEmpty(model.socstudymrks) ? model.socstudymrks : string.Empty));
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks) ? model.artmrks : string.Empty));
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks) ? model.wemrks : string.Empty));
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks) ? model.ptmrks : string.Empty));

                report.SetParameterValue("engname", (!string.IsNullOrEmpty(model.engname) ? model.engname : string.Empty));
                report.SetParameterValue("marathiname", (!string.IsNullOrEmpty(model.marathiname) ? model.marathiname : string.Empty));
                report.SetParameterValue("hindiname", (!string.IsNullOrEmpty(model.hindiname) ? model.hindiname : string.Empty));
                report.SetParameterValue("mathsname", (!string.IsNullOrEmpty(model.mathsname) ? model.mathsname : string.Empty));
                report.SetParameterValue("sciencename", (!string.IsNullOrEmpty(model.sciencename) ? model.sciencename : string.Empty));
                report.SetParameterValue("socstudyname", (!string.IsNullOrEmpty(model.socstudyname) ? model.socstudyname : string.Empty));
                report.SetParameterValue("artname", (!string.IsNullOrEmpty(model.artname) ? model.artname : string.Empty));
                report.SetParameterValue("wename", (!string.IsNullOrEmpty(model.wename) ? model.wename : string.Empty));
                report.SetParameterValue("ptname", (!string.IsNullOrEmpty(model.ptname) ? model.ptname : string.Empty));

                report.SetParameterValue("percentage", model.percent.ToString("0.00"));

                string path = "\\Reports_Files\\Marksheet\\Marksheet_Std5Exam_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetFinalExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport1to7Final.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);
                report.SetParameterValue("engmrks", (!string.IsNullOrEmpty(model.engmrks) ? model.engmrks : string.Empty));
                report.SetParameterValue("marathimrks", (!string.IsNullOrEmpty(model.marathimrks) ? model.marathimrks : string.Empty));
                report.SetParameterValue("hindimrks", (!string.IsNullOrEmpty(model.hindimrks) ? model.hindimrks : string.Empty));
                report.SetParameterValue("mathsmrks", (!string.IsNullOrEmpty(model.mathsmrks) ? model.mathsmrks : string.Empty));
                report.SetParameterValue("sciencemrks", (!string.IsNullOrEmpty(model.sciencemrks) ? model.sciencemrks : string.Empty));
                report.SetParameterValue("socstudymrks", (!string.IsNullOrEmpty(model.socstudymrks) ? model.socstudymrks : string.Empty));
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks) ? model.artmrks : string.Empty));
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks) ? model.wemrks : string.Empty));
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks) ? model.ptmrks : string.Empty));

                report.SetParameterValue("engmrks2", (!string.IsNullOrEmpty(model.engmrks2) ? model.engmrks2 : string.Empty));
                report.SetParameterValue("marathimrk2", (!string.IsNullOrEmpty(model.marathimrks2) ? model.marathimrks2 : string.Empty));
                report.SetParameterValue("hindimrks2", (!string.IsNullOrEmpty(model.hindimrks2) ? model.hindimrks2 : string.Empty));
                report.SetParameterValue("mathsmrks2", (!string.IsNullOrEmpty(model.mathsmrks2) ? model.mathsmrks2 : string.Empty));
                report.SetParameterValue("sciencemrks2", (!string.IsNullOrEmpty(model.sciencemrks2) ? model.sciencemrks2 : string.Empty));
                report.SetParameterValue("socstudymrks2", (!string.IsNullOrEmpty(model.socstudymrks2) ? model.socstudymrks2 : string.Empty));
                report.SetParameterValue("artsmrks2", (!string.IsNullOrEmpty(model.artmrks2) ? model.artmrks2 : string.Empty));
                report.SetParameterValue("wemrks2", (!string.IsNullOrEmpty(model.wemrks2) ? model.wemrks2 : string.Empty));
                report.SetParameterValue("ptmrks2", (!string.IsNullOrEmpty(model.ptmrks2) ? model.ptmrks2 : string.Empty));

                report.SetParameterValue("engname", (!string.IsNullOrEmpty(model.engname) ? model.engname : string.Empty));
                report.SetParameterValue("marathiname", (!string.IsNullOrEmpty(model.marathiname) ? model.marathiname : string.Empty));
                report.SetParameterValue("hindiname", (!string.IsNullOrEmpty(model.hindiname) ? model.hindiname : string.Empty));
                report.SetParameterValue("mathsname", (!string.IsNullOrEmpty(model.mathsname) ? model.mathsname : string.Empty));
                report.SetParameterValue("sciencename", (!string.IsNullOrEmpty(model.sciencename) ? model.sciencename : string.Empty));
                report.SetParameterValue("socstudyname", (!string.IsNullOrEmpty(model.socstudyname) ? model.socstudyname : string.Empty));
                report.SetParameterValue("artname", (!string.IsNullOrEmpty(model.artname) ? model.artname : string.Empty));
                report.SetParameterValue("wename", (!string.IsNullOrEmpty(model.wename) ? model.wename : string.Empty));
                report.SetParameterValue("ptname", (!string.IsNullOrEmpty(model.ptname) ? model.ptname : string.Empty));

                report.SetParameterValue("percentage", model.percent.ToString("0.00"));
                report.SetParameterValue("reopendate", string.Empty);
                report.SetParameterValue("reopentime", string.Empty);
                report.SetParameterValue("leavedate", string.Empty);
                report.SetParameterValue("leavetime", string.Empty);

                report.SetParameterValue("attendance", (!string.IsNullOrEmpty(model.attendance) ? model.attendance : string.Empty));
                report.SetParameterValue("teachername", (!string.IsNullOrEmpty(model.teachername) ? model.teachername : string.Empty));
                report.SetParameterValue("hm_name", (!string.IsNullOrEmpty(model.principalname) ? model.principalname : string.Empty));
                report.SetParameterValue("isreexam", "");

                string path = "\\Reports_Files\\Marksheet\\Marksheet_FinalExamResult_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }

        private string GetExamResult(StudentReportCardViewModel model)
        {
            ReportDocument report = new ReportDocument();
            try
            {
                report.Load(HttpContext.Current.Server.MapPath("\\Reports\\Marksheet\\MarksheetReport1to7.rpt"));
                report.SetDataSource(model.studentds.Tables[0]);
                report.SetParameterValue("engmrks", (!string.IsNullOrEmpty(model.engmrks) ? model.engmrks : string.Empty));
                report.SetParameterValue("marathimrks", (!string.IsNullOrEmpty(model.marathimrks) ? model.marathimrks : string.Empty));
                report.SetParameterValue("hindimrks", (!string.IsNullOrEmpty(model.hindimrks) ? model.hindimrks : string.Empty));
                report.SetParameterValue("mathsmrks", (!string.IsNullOrEmpty(model.mathsmrks) ? model.mathsmrks : string.Empty));
                report.SetParameterValue("sciencemrks", (!string.IsNullOrEmpty(model.sciencemrks) ? model.sciencemrks : string.Empty));
                report.SetParameterValue("socstudymrks", (!string.IsNullOrEmpty(model.socstudymrks) ? model.socstudymrks : string.Empty));
                report.SetParameterValue("artmrks", (!string.IsNullOrEmpty(model.artmrks) ? model.artmrks : string.Empty));
                report.SetParameterValue("wemrks", (!string.IsNullOrEmpty(model.wemrks) ? model.wemrks : string.Empty));
                report.SetParameterValue("ptmrks", (!string.IsNullOrEmpty(model.ptmrks) ? model.ptmrks : string.Empty));
                report.SetParameterValue("engname", (!string.IsNullOrEmpty(model.engname) ? model.engname : string.Empty));
                report.SetParameterValue("marathiname", (!string.IsNullOrEmpty(model.marathiname) ? model.marathiname : string.Empty));
                report.SetParameterValue("hindiname", (!string.IsNullOrEmpty(model.hindiname) ? model.hindiname : string.Empty));
                report.SetParameterValue("mathsname", (!string.IsNullOrEmpty(model.mathsname) ? model.mathsname : string.Empty));
                report.SetParameterValue("sciencename", (!string.IsNullOrEmpty(model.sciencename) ? model.sciencename : string.Empty));
                report.SetParameterValue("socstudyname", (!string.IsNullOrEmpty(model.socstudyname) ? model.socstudyname : string.Empty));
                report.SetParameterValue("artname", (!string.IsNullOrEmpty(model.artname) ? model.artname : string.Empty));
                report.SetParameterValue("wename", (!string.IsNullOrEmpty(model.wename) ? model.wename : string.Empty));
                report.SetParameterValue("ptname", (!string.IsNullOrEmpty(model.ptname) ? model.ptname : string.Empty));
                report.SetParameterValue("percentage", model.percent.ToString("0.00"));

                string path = "\\Reports_Files\\Marksheet\\Marksheet_ExamResult_" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".pdf";
                string pdfFilePath = HttpContext.Current.Server.MapPath(path);
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);
                return path;
            }
            catch (Exception ex)
            {
                string docPath = "\\Reports_Files\\Marksheet\\";
                File.WriteAllText(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(docPath), DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".txt"), ex.Message);
                return null;
            }
        }
    }
}
