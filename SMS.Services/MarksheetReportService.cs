using Newtonsoft.Json;
using SMS.DataTransfer.Models;
using SMS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services
{
    public class MarksheetReportService : BaseService, IMarksheetReportService
    {
        public string GetReexamVTeacerReport(string url, DataTable datatable, string schoolname, string academicyear, string teachername)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                teachername = teachername,
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetVIToVIIOverallSummaryReport(string url, DataTable table,
                        string standard, string division, string teachername, string hm_name, string schoolname,
                        string scitr, string sstr, string pttr, string hintr,
                        string martr, string engtr, string mathtr, string wrktr, string arttr, string year)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetOverallSummmaryReportViewModel
            {
                table = table,
                std = standard,
                div = division,
                teachername = teachername,
                hm_name = hm_name,
                schoolname = schoolname,
                scitr = scitr,
                sstr = sstr,
                pttr = pttr,
                hintr = hintr,
                martr = martr,
                engtr = engtr,
                mathtr = mathtr,
                wrktr = wrktr,
                arttr = arttr,
                academicyear = year
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetIIIToVOverallSummaryReport(string url, DataTable table,
                        string standard, string division, string teachername, string hm_name,
                        string schoolname, string pttr, string hintr, string martr, string engtr,
                        string mathtr, string evstr, string wrktr, string arttr, string year)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetOverallSummmaryReportViewModel
            {
                table = table,
                std = standard,
                div = division,
                teachername = teachername,
                hm_name = hm_name,
                schoolname = schoolname,
                pttr = pttr,
                hintr = hintr,
                martr = martr,
                engtr = engtr,
                mathtr = mathtr,
                evstr = evstr,
                wrktr = wrktr,
                arttr = arttr,
                academicyear = year
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetIToIIOverallSummaryReport(string url, DataTable table, string standard, string division,
            string teachername, string hm_name, string schoolname, string pttr, string martr,
            string engtr, string mathtr, string evstr, string wrktr, string arttr, string year)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetOverallSummmaryReportViewModel
            {
                table = table,
                std = standard,
                div = division,
                teachername = teachername,
                hm_name = hm_name,
                schoolname = schoolname,
                pttr = pttr,
                martr = martr,
                engtr = engtr,
                mathtr = mathtr,
                evstr = evstr,
                wrktr = wrktr,
                arttr = arttr,
                academicyear = year
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetStandardGradeReportStdItoVII(string url, DataTable datatable, string schoolname,
            string academicyear, string hm_name)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
                hm_name = hm_name,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetOverallSummaryReport(string url, DataTable datatable, string std, string div, string
            teachername, string hm_name, string scitr, string sstr, string pttr,
            string hintr, string martr, string engtr, string mathtr, string santr, string wrktr,
            string arttr, string year)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetOverallSummmaryReportViewModel
            {
                table = datatable,
                std = std,
                div = div,
                teachername = teachername,
                hm_name = hm_name,
                scitr = scitr,
                sstr = sstr,
                pttr = pttr,
                hintr = hintr,
                martr = martr,
                engtr = engtr,
                mathtr = mathtr,
                santr = santr,
                wrktr = wrktr,
                arttr = arttr,
                academicyear = year,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetDynamicClassTeacherReport(string url, DataTable datatable, string std, string div, string
            teachername, string academicyear, string schoolname, string hmname)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                std = std,
                div = div,
                teachername = teachername,
                schoolname = schoolname,
                academicyear = academicyear,
                hm_name = hmname
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetPerformanceKeySubjectReport(string url, MarksheetPerformanceReportViewModel
            marksheetPerformance)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(marksheetPerformance), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetLearingOutcomeItoVII(string url, string standard,
       string division, string lessthirty, string thirtythree, string fourtyone,
       string fiftyone, string sixtyone, string seventyone, string eightyone,
       string nintyone, string schoolname, string teacername, int classstrenth, string year)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                classstrenth = classstrenth,
                teachername = teacername,
                std = standard,
                div = division,
                lessthirty = lessthirty,
                thirtythee = thirtythree,
                fiftyone = fiftyone,
                fourtyone = fourtyone,
                sixtyone = sixtyone,
                seventyone = seventyone,
                eightyone = eightyone,
                nintyone = nintyone,
                schoolname = schoolname,
                academicyear = year,
            }), Encoding.UTF8, _MediaType) ;
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }


        public string GetLearingOutcomeCollage(string url, string standard,
            string division, string lessthirty, string thirtythree, string fourtyone,
            string fiftyone, string sixtyone, string seventyone, string eightyone,
            string nintyone, string schoolname, string teacername, int classstrenth)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                classstrenth = classstrenth,
                teachername = teacername,
                std = standard,
                div = division,
                lessthirty = lessthirty,
                thirtythee = thirtythree,
                fiftyone = fiftyone,
                fourtyone = fourtyone,
                sixtyone = sixtyone,
                seventyone = seventyone,
                eightyone = eightyone,
                nintyone = nintyone,
                schoolname = schoolname,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetCastePercentageCollage(string url, DataTable datatable, string standard,
                string division, string teachername, string totalgirls, string totalboys,
                string totalstud, string academicyear, string schoolname)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                std = standard,
                div = division,
                teachername = teachername,
                totalgirls = totalgirls,
                totalboys = totalboys,
                totalstud = totalstud,
                schoolname = schoolname,
                academicyear = academicyear,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetMarkListReport(string url, DataTable datatable, string schoolname,
        string academicyear)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetConsolidatedReport(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, string sddaorwe)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                sdaaorwe = sddaorwe,
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
                teachername = teachername,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetAverageReportCollage(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, int outoftotal)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                outoftotal = outoftotal,
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
                teachername = teachername,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetAverageReport(string url, DataTable datatable, string schoolname,
         string academicyear, string teachername)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
                teachername = teachername,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetSubjectReport(string url, DataTable datatable, string schoolname,
        string academicyear, string teachername, string subjectname, string standard,
        string div, string examname, string subjectteacher = "")
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear,
                teachername = teachername,
                subjectname = subjectname,
                std = standard,
                div = div,
                examname = examname,
                subjectteacher = subjectteacher,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetEGradeReport(string url, DataTable datatable, string schoolname,
        string academicyear)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetTeacerReport_Collage(string url, DataTable datatable, string schoolname,
            string academicyear, string teachername, int outoftotal)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                outoftotal = outoftotal,
                teachername = teachername,
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }
        public string GetTeacerReport(string url, DataTable datatable, string schoolname, string academicyear, string teachername)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new MarksheetReportViewModel
            {
                teachername = teachername,
                table = datatable,
                schoolname = schoolname,
                academicyear = academicyear
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }
    }
}
