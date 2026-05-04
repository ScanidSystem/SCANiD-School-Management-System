using Newtonsoft.Json;
using SMS.DataTransfer.Models;
using SMS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMS.Services
{
    public class StaffAttendanceReportService : BaseService, IStaffAttendanceReportService
    {
        public string GetPresentisomReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                fromdate = fromdate,
                todate = todate,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetAbsentisomReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                fromdate = fromdate,
                todate = todate,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetLateComersReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                fromdate = fromdate,
                todate = todate,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result)!;
            }
            return string.Empty;
        }

        public string GetEarlyGoersReport(string url, DataTable table,
            string schoolname, string address, string logopath, string fromdate, string todate)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                fromdate = fromdate,
                todate = todate,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result)!;
            }
            return string.Empty;
        }

        public string GetMonthlyReport(string url, StaffMonthlyReportViewModel model)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(model), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result)!;
            }
            return string.Empty;
        }

        public string GetConsolidatedReport(string url, DataTable table, int days,
            string schoolname, string address, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                days = days
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result)!;
            }
            return string.Empty;
        }

        public string GetMonthlyInOutStaffReport(string url, DataTable table,
         string schoolname, string address, string logopath,string fromdate, string todate)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StafftAttendanceReportApiModel
            {
                table = table,
                schoolname = schoolname,
                address = address,
                logopath = logopath,
                fromdate = fromdate,
                todate = todate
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
