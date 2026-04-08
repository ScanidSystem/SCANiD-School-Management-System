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
    public class ResultService : BaseService, IResultService
    {
        public string GetCollageFinalResult(string url, CollegeStudentReportViewModel model)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(model), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }
        
        public string GetFinalResult(string url, StudentReportCardViewModel model)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(model), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }


        public ApiResponseModel GetFinalResultVIII(string url, StudentReportCardViewModel model)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(model), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<ApiResponseModel>(response.Content.ReadAsStringAsync().Result);
            }
            return new ApiResponseModel { status = false };
        }


        public string GetResult(string url, StudentReportCardViewModel model)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(model), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }
    }
}
