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
    public class StudentNotificationReportService : BaseService, IStudentNotificationReportService
    {
        public string GetAutoInOutReport(string url, DataTable datatable)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }


        public string GetAutoPreviewReport(string url, DataTable datatable)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetSMSNotSentReport(string url, DataTable datatable)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetPreviewReport(string url, DataTable datatable)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetInOutReport(string url, DataTable datatable)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetPunchReport(string url, DataTable datatable, List<string> standards, string schoolname, string address)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
                standards = standards,
                schoolname = schoolname,
                address = address
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetTotalReport(string url, DataTable datatable, string schoolname, string address, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new StudentNotificationReportApiModel
            {
                datatable = datatable,
                schoolname = schoolname,
                address = address,
                logopath = logopath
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
