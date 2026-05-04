
using Newtonsoft.Json;
using SMS.DataTransfer.Models;
using SMS.Services.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services
{
    public class FeesReportService : BaseService, IFeesReportService
    {

        public string GetConcessionReport(string url, DataTable datatable, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetFreeshipReport(string url, DataTable datatable, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetFeesReceiptsCancelledReport(string url, DataTable datatable, string schoolname, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                schoolname = schoolname,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetDetailedSummaryReport(string url, DataTable datatable, string fromdate, string todate, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                fromdate = fromdate,
                todate = todate,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetSummaryReport(string url, DataTable datatable, string fromdate, string todate, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                fromdate = fromdate,
                todate = todate,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetFeesDailyRegisterAuditReport(string url, DataTable datatable, string fromdate, string todate, string accountname, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                fromdate = fromdate,
                todate = todate,
                accountname = accountname,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetFeesDailyRegisterFullReport(string url, DataTable datatable, string fromdate, string todate, string accountname, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                fromdate = fromdate,
                todate = todate,
                accountname = accountname,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }


        public string GetFeesCollectionDailyReport(string url, DataTable datatable, string fromdate, string todate, string amtpaid, string total,
                                                   string fine, string concession, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                fromdate = fromdate,
                todate = todate,
                amtpaid = amtpaid,
                total = total,
                fine = fine,
                concession = concession,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetFeesCollectionDailyByPayemntModeReport(string url, DataTable datatable, string receiptheader, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                receiptheader = receiptheader,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetOutstandingReport(string url, DataTable datatable, string month, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                month = month,
                logopath = logopath
            }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetOutstandingReportWithDateFilter(string url, DataTable datatable, string month, string fromdate, string todate, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new FeesCollectionDailyReportApiModel
            {
                datatable = datatable,
                month = month,
                fromdate = fromdate,
                todate = todate,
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
