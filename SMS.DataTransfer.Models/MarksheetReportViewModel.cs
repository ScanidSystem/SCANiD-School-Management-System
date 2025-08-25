using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SMS.DataTransfer.Models
{
    public class MarksheetPerformanceReportViewModel
    {
        public string std { get; set; }
        public string div { get; set; }
        public int classstrenth { get; set; }
        public string lang1a { get; set; }
        public string lang2a { get; set; }
        public string lang3a { get; set; }
        public string scia { get; set; }
        public string ssa { get; set; }

        public string matha { get; set; }
        public string lang1b { get; set; }
        public string lang2b { get; set; }
        public string lang3b { get; set; }
        public string scib { get; set; }
        public string ssb { get; set; }
        public string mathb { get; set; }
        public string lang1c { get; set; }

        public string lang2c { get; set; }
        public string lang3c { get; set; }
        public string scic { get; set; }
        public string ssc { get; set; }
        public string mathc { get; set; }
        public string lang1d { get; set; }
        public string lang2d { get; set; }
        public string lang3d { get; set; }

        public string scid { get; set; }
        public string ssd { get; set; }
        public string mathd { get; set; }
        public string lang1e { get; set; }
        public string lang2e { get; set; }
        public string lang3e { get; set; }
        public string scie { get; set; }
        public string sse { get; set; }
        public string mathe { get; set; }
        public string teachername { get; set; }
        public string hm_name { get; set; }
        public string year { get; set; }

    }
    public class MarksheetReportViewModel
    {
        public DataTable table {  get; set; }
        public string schoolname { get; set; }
        public string academicyear { get; set; }
        public int classstrenth { get; set; }
        public string teachername { get; set; }
        public int outoftotal { get; set; }
        public string subjectname { get; set; }
        public string sdaaorwe {  get; set; }
        public string std {  get; set; }
        public string div { get; set; }
        public string examname { get; set; }
        public string subjectteacher {  get; set; }
        public string totalgirls { get; set; }
        public string totalboys { get; set; }
        public string totalstud { get; set; }
        public string lessthirty { get; set; }
        public string thirtythee { get; set; }
        public string fourtyone { get; set; }
        public string fiftyone { get; set; }
        public string sixtyone { get; set; }
        public string seventyone { get; set; }
        public string eightyone { get; set; }
        public string nintyone { get; set; }
        public string hm_name { get; set; }
    }
}
