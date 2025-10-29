using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;
using SMS.Filters;
using SMS.Helpers;
using SMS.Models.ViewModels.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SMS.Controllers
{
    [Authorize(Policy = "MMECookieScheme")]
    [ServiceFilter(typeof(SMSExceptionFilter))]
    public class BaseController : Controller
    {
        public BaseController()
        {
        }

        //public SMSAppDBContext GetContext()
        //{
        //    return DBContextFactory.Create("");
        //}


        public string? GetNewUserId()
        {
            var claim = User?.Claims.FirstOrDefault(x => x.Type == "UserId");
          
            return claim?.Value;

        }

        public string? GetOrganizationId()
        {
            var claim = User?.Claims.FirstOrDefault(x => x.Type == "OrgId");
            return claim?.Value;
        }

        public string GetFeesAccount()
        {
            return (HttpContext != null && HttpContext.Session != null && HttpContext.Session.Keys.Contains("Session_Fees_Account")) ? HttpContext.Session.GetString("Session_Fees_Account").ToString() : string.Empty;
        }

        public Guid GetUserId()
        {
            if (User.Identity.IsAuthenticated)
            {
                return Guid.Parse(User.Claims.Where(i => i.Type == ClaimTypes.GroupSid).FirstOrDefault().Value);
            }
            return Guid.Empty;
        }

        public string GetSchoolName()
        {
            if (User.Identity.IsAuthenticated)
            {
                return User.Claims.Where(i => i.Type == ClaimTypes.Locality).FirstOrDefault().Value;
            }
            return string.Empty;
        }

        public string GetUsername()
        {
            if (User.Identity.IsAuthenticated)
            {
                return User.Claims.Where(i => i.Type == ClaimTypes.Name).FirstOrDefault().Value;
            }
            return string.Empty;
        }

        public string GetAcademicYear()
        {
            if (User.Identity.IsAuthenticated)
            {
                return User.Claims.Where(i => i.Type == ClaimTypes.GivenName).FirstOrDefault().Value;
            }
            return string.Empty;
        }

        public List<T> ConvertToList<T>(DataTable dt)
        {
            var columnNames = dt.Columns.Cast<DataColumn>()
                    .Select(c => c.ColumnName)
                    .ToList();
            var properties = typeof(T).GetProperties();

            return dt.AsEnumerable().Select(row =>
            {
                var objT = Activator.CreateInstance<T>();

                foreach (var pro in properties)
                {
                    var column = columnNames
                        .FirstOrDefault(c => c.Equals(pro.Name, StringComparison.OrdinalIgnoreCase));
                    if (pro.Name.ToLower() == "sms")
                    {
                        int a = 10;
                    }
                    if (column != null)
                    {
                        PropertyInfo pI = objT.GetType().GetProperty(pro.Name);
                        if (pI != null)
                        {
                            object value = row[column];

                            if (pI.PropertyType == typeof(bool) || pI.PropertyType == typeof(bool?))
                            {
                                // Handle Boolean conversion explicitly
                                if (value == DBNull.Value || value == null)
                                {
                                    pI.SetValue(objT, null);
                                }
                                else
                                {
                                    bool boolValue;
                                    if (value.ToString() == "1")
                                    {
                                        boolValue = Convert.ToBoolean(1);
                                        pI.SetValue(objT, boolValue);
                                    }
                                    else if (value.ToString() == "0")
                                    {
                                        boolValue = Convert.ToBoolean(0);
                                        pI.SetValue(objT, boolValue);
                                    }
                                    else
                                    {
                                        // Log or handle the error as appropriate
                                        throw new InvalidCastException($"Unable to convert '{value}' to Boolean.");
                                    }
                                }
                            }
                            else if (pI.PropertyType == typeof(byte[]))
                            {
                                // Handle byte[] conversion explicitly
                                if (value == DBNull.Value || value == null)
                                {
                                    pI.SetValue(objT, null);
                                }
                                else
                                {
                                    pI.SetValue(objT, Convert.ChangeType(value, typeof(byte[])));
                                }
                            }
                            else
                            {
                                // For other types, use Convert.ChangeType
                                pI.SetValue(objT, value == DBNull.Value ? null : Convert.ChangeType(value, pI.PropertyType));
                            }
                        }
                    }
                }
                return objT;
            }).ToList();
        }
        public DataTable ToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties =
                TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }

        public byte[] ExportToCSVFileOpenXML(System.Data.DataTable dt)
        {
            DataSet ds = new DataSet();
            System.Data.DataTable dtCopy = new System.Data.DataTable();
            dtCopy = dt.Copy();
            ds.Tables.Add(dtCopy);
            try
            {
                byte[] returnBytes = null;
                MemoryStream mem = new MemoryStream();
                var workbook = SpreadsheetDocument.Create(mem, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
                {
                    var workbookPart = workbook.AddWorkbookPart();
                    workbook.WorkbookPart.Workbook = new DocumentFormat.OpenXml.Spreadsheet.Workbook();
                    workbook.WorkbookPart.Workbook.Sheets = new DocumentFormat.OpenXml.Spreadsheet.Sheets();
                    foreach (System.Data.DataTable table in ds.Tables)
                    {
                        var sheetPart = workbook.WorkbookPart.AddNewPart<WorksheetPart>();
                        var sheetData = new DocumentFormat.OpenXml.Spreadsheet.SheetData();
                        sheetPart.Worksheet = new DocumentFormat.OpenXml.Spreadsheet.Worksheet(sheetData);

                        DocumentFormat.OpenXml.Spreadsheet.Sheets sheets = workbook.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>();
                        string relationshipId = workbook.WorkbookPart.GetIdOfPart(sheetPart);

                        uint sheetId = 1;
                        if (sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Count() > 0)
                        {
                            sheetId =
                                sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Select(s => s.SheetId.Value).Max() + 1;
                        }

                        DocumentFormat.OpenXml.Spreadsheet.Sheet sheet = new DocumentFormat.OpenXml.Spreadsheet.Sheet() { Id = relationshipId, SheetId = sheetId, Name = table.TableName };
                        sheets.Append(sheet);

                        DocumentFormat.OpenXml.Spreadsheet.Row headerRow = new DocumentFormat.OpenXml.Spreadsheet.Row();

                        List<String> columns = new List<string>();
                        foreach (System.Data.DataColumn column in table.Columns)
                        {
                            columns.Add(column.ColumnName);

                            DocumentFormat.OpenXml.Spreadsheet.Cell cell = new DocumentFormat.OpenXml.Spreadsheet.Cell();
                            cell.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.String;
                            cell.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue(column.ColumnName.ToUpper());
                            headerRow.AppendChild(cell);
                        }


                        sheetData.AppendChild(headerRow);

                        foreach (System.Data.DataRow dsrow in table.Rows)
                        {
                            DocumentFormat.OpenXml.Spreadsheet.Row newRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                            foreach (String col in columns)
                            {
                                DocumentFormat.OpenXml.Spreadsheet.Cell cell = new DocumentFormat.OpenXml.Spreadsheet.Cell();
                                cell.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.String;
                                cell.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue(dsrow[col].ToString()); //
                                newRow.AppendChild(cell);
                            }

                            sheetData.AppendChild(newRow);
                        }

                    }
                }
                workbook.WorkbookPart.Workbook.Save();
                workbook.Close();

                returnBytes = mem.ToArray();

                return returnBytes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public byte[] ExportToCSVFileOpenXML(List<System.Data.DataTable> dtTables)
        {
            DataSet ds = new DataSet();
            System.Data.DataTable dtCopy = new System.Data.DataTable();
            if (dtTables != null && dtTables.Count > 0)
            {
                foreach (var datatable in dtTables)
                {
                    dtCopy = datatable.Copy();
                    ds.Tables.Add(dtCopy);
                }
            }
            try
            {
                byte[] returnBytes = null;
                MemoryStream mem = new MemoryStream();
                var workbook = SpreadsheetDocument.Create(mem, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
                {
                    var workbookPart = workbook.AddWorkbookPart();
                    workbook.WorkbookPart.Workbook = new DocumentFormat.OpenXml.Spreadsheet.Workbook();
                    workbook.WorkbookPart.Workbook.Sheets = new DocumentFormat.OpenXml.Spreadsheet.Sheets();
                    foreach (System.Data.DataTable table in ds.Tables)
                    {
                        var sheetPart = workbook.WorkbookPart.AddNewPart<WorksheetPart>();
                        var sheetData = new DocumentFormat.OpenXml.Spreadsheet.SheetData();
                        sheetPart.Worksheet = new DocumentFormat.OpenXml.Spreadsheet.Worksheet(sheetData);

                        DocumentFormat.OpenXml.Spreadsheet.Sheets sheets = workbook.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>();
                        string relationshipId = workbook.WorkbookPart.GetIdOfPart(sheetPart);

                        uint sheetId = 1;
                        if (sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Count() > 0)
                        {
                            sheetId =
                                sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Select(s => s.SheetId.Value).Max() + 1;
                        }

                        DocumentFormat.OpenXml.Spreadsheet.Sheet sheet = new DocumentFormat.OpenXml.Spreadsheet.Sheet() { Id = relationshipId, SheetId = sheetId, Name = table.TableName };
                        sheets.Append(sheet);

                        DocumentFormat.OpenXml.Spreadsheet.Row headerRow = new DocumentFormat.OpenXml.Spreadsheet.Row();

                        List<String> columns = new List<string>();
                        foreach (System.Data.DataColumn column in table.Columns)
                        {
                            columns.Add(column.ColumnName);

                            DocumentFormat.OpenXml.Spreadsheet.Cell cell = new DocumentFormat.OpenXml.Spreadsheet.Cell();
                            cell.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.String;
                            cell.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue(column.ColumnName.ToUpper());
                            headerRow.AppendChild(cell);
                        }


                        sheetData.AppendChild(headerRow);

                        foreach (System.Data.DataRow dsrow in table.Rows)
                        {
                            DocumentFormat.OpenXml.Spreadsheet.Row newRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                            foreach (String col in columns)
                            {
                                DocumentFormat.OpenXml.Spreadsheet.Cell cell = new DocumentFormat.OpenXml.Spreadsheet.Cell();
                                cell.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.String;
                                cell.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue(dsrow[col].ToString()); //
                                newRow.AppendChild(cell);
                            }

                            sheetData.AppendChild(newRow);
                        }

                    }
                }
                workbook.WorkbookPart.Workbook.Save();
                workbook.Close();

                returnBytes = mem.ToArray();

                return returnBytes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataTable ReadExcelFile(string FileName, out List<string> ErrorMessages)
        {
            ErrorMessages = new List<string>();
            DataTable dataTable = new DataTable();

            // Open the Excel file in Read Mode using OpenXml.
            using (SpreadsheetDocument doc = SpreadsheetDocument.Open(FileName, false))
            {
                //Read the first Sheet from Excel file.
                Sheet sheet = doc.WorkbookPart.Workbook.Sheets.GetFirstChild<Sheet>();

                //Get the Worksheet instance.
                Worksheet worksheet = (doc.WorkbookPart.GetPartById(sheet.Id.Value) as WorksheetPart).Worksheet;

                //Fetch all the rows present in the Worksheet.
                IEnumerable<Row> rows = worksheet.GetFirstChild<SheetData>().Descendants<Row>();

                //Create a new DataTable.
                var RowIndex = 0;
                //Loop through the Worksheet rows.
                foreach (Row row in rows)
                {
                    RowIndex++;
                    //Use the first row to add columns to DataTable.
                    if (RowIndex == 1)
                    {
                        foreach (Cell cell in row.Descendants<Cell>())
                        {
                            dataTable.Columns.Add(GetValue(doc, cell));
                        }
                    }
                    else
                    {
                        //Add rows to DataTable.
                        dataTable.Rows.Add();
                        int i = 0;
                        foreach (Cell cell in SpreedsheetHelper.GetRowCells(row))
                        {
                            dataTable.Rows[dataTable.Rows.Count - 1][i] = GetValue(doc, cell);
                            i++;
                        }
                    }
                }
                return dataTable;

            }
        }

        public List<DataTable> ReadExcelFileSheets(string FileName, out List<string> ErrorMessages)
        {
            ErrorMessages = new List<string>();
            var dataTables = new List<DataTable>();

            // Open the Excel file in Read Mode using OpenXml.
            using (SpreadsheetDocument doc = SpreadsheetDocument.Open(FileName, false))
            {
                //Read the first Sheet from Excel file.
                var sheets = doc.WorkbookPart.Workbook.Sheets;

                foreach (Sheet sheet in sheets)
                {
                    //Get the Worksheet instance.
                    Worksheet worksheet = (doc.WorkbookPart.GetPartById(sheet.Id.Value) as WorksheetPart).Worksheet;

                    //Fetch all the rows present in the Worksheet.
                    IEnumerable<Row> rows = worksheet.GetFirstChild<SheetData>().Descendants<Row>();

                    //Create a new DataTable.
                    var RowIndex = 0;
                    var dataTable = new DataTable();
                    //Loop through the Worksheet rows.
                    foreach (Row row in rows)
                    {
                        RowIndex++;
                        //Use the first row to add columns to DataTable.
                        if (RowIndex == 1)
                        {
                            foreach (Cell cell in row.Descendants<Cell>())
                            {
                                dataTable.Columns.Add(GetValue(doc, cell));
                            }
                        }
                        else
                        {
                            //Add rows to DataTable.
                            dataTable.Rows.Add();
                            int i = 0;
                            foreach (Cell cell in SpreedsheetHelper.GetRowCells(row))
                            {
                                dataTable.Rows[dataTable.Rows.Count - 1][i] = GetValue(doc, cell);
                                i++;
                            }
                        }
                    }

                    dataTable.TableName = sheet.Name;
                    dataTables.Add(dataTable);
                }
            }

            return dataTables;
        }


        private string GetValue(SpreadsheetDocument doc, Cell cell)
        {
            string value = string.Empty;
            if (cell.CellValue != null)
            {
                value = cell.CellValue.InnerText;
                if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
                {
                    return doc.WorkbookPart.SharedStringTablePart.SharedStringTable.ChildElements.GetItem(int.Parse(value)).InnerText;
                }
            }
            return value;
        }
    }
}
