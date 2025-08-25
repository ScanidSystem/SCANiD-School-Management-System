using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Services.Interfaces
{
    public interface IFeesService
    {
        string GetCashRecipet(string url, DataTable datatable, string total, string balance, string receiptname, string logopath);
        string GetChequeReceipt(string url, DataTable datatable, string total, string receiptname, string logopath);
    }
}
