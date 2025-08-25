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
    public class FeeService : BaseService, IFeesService
    {
        public string GetCashRecipet(string url, DataTable datatable, string total, string balance, string receiptname, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new CashRecipetApiModel { datatable = datatable, total = total, balance = balance, receiptname = receiptname, logopath = logopath  }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

        public string GetChequeReceipt(string url, DataTable datatable, string total, string receiptname, string logopath)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(_HeaderType));
            Uri uri = new Uri(url);
            var data = new System.Net.Http.StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new CashRecipetApiModel { datatable = datatable, total = total, receiptname = receiptname, logopath = logopath }), Encoding.UTF8, _MediaType);
            HttpResponseMessage response = client.PostAsync(uri, data).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<string>(response.Content.ReadAsStringAsync().Result);
            }
            return string.Empty;
        }

    }
}
