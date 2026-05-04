using Azure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SMS.DAL.Interfaces;
using SMS.EF;
using SMS.Helpers;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
<<<<<<< HEAD
using System.Threading.Tasks;
=======
using System.Web.Mvc;
>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8

namespace SMS.Notification
{
    public class NotificationService : INotificationService
    {

        private readonly IConfiguration _connectionString;
        private readonly SMSAppDBContext _context;
        //.GetConnectionString("SMSAppDBContext")
        public NotificationService(IConfiguration configuration, SMSAppDBContext sMSAppDB)
        {
            _connectionString = configuration;
            _context = sMSAppDB;
           
        }

        public NotificationResultModel StudentNotification(string schoolname, int studentid, string mobile, string alternamemobile,
            string email, string messagetemplate, string message, string sentby, string academicyear, string Log_Type = Notification_Log_Type.Student, int punchtype = 0)
        {
           // var _context = GetContext(schoolname);
            var schoolDetails = _context.Schools.FirstOrDefault();
            if (schoolDetails == null)
            {
                return new NotificationResultModel { status = ResponseMessages.error, message = "School Details are incomplete, please enter the school details to send sms, email or whatsapp notification(s)." };
            }

            if (!string.IsNullOrEmpty(mobile))
            {
                var smsProvider = _context.SmsSettings.Where(a => a.isactive == true && a.activesms == "True").FirstOrDefault();
                if (smsProvider == null)
                {
                    return new NotificationResultModel { status = ResponseMessages.success, message = "No active SMS Settings are found, please create one to send sms notification(s)." };
                }
                if (smsProvider.smsprovider == SMS_Provider_Lookup.SMSCountry)
                {
                    var status = SMS_COUNTRY_SMS(schoolname, mobile, message).Result;
                    // log
                    Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.SMSCountry, mobile, sentby, academicyear, Log_Type, punchtype);
                    if (!status.result && !string.IsNullOrEmpty(alternamemobile))
                    {
                        status = SMS_COUNTRY_SMS(schoolname, alternamemobile, message).Result;
                        // log
                        Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.SMSCountry, alternamemobile, sentby, academicyear, Log_Type, punchtype);
                    }
                }
                else if (smsProvider.smsprovider == SMS_Provider_Lookup.NimbusBizSMS)
                {
                    var status = NIMBUS_BIZ_SMS(schoolname, mobile, message, messagetemplate.ToString()).Result;
                    // log
                    Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.NimbusBizSMS, mobile, sentby, academicyear, Log_Type, punchtype);
                    if (!status.result && !string.IsNullOrEmpty(alternamemobile))
                    {
                        status = NIMBUS_BIZ_SMS(schoolname, alternamemobile, message, messagetemplate.ToString()).Result;
                        // log
                        Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.NimbusBizSMS, alternamemobile, sentby, academicyear, Log_Type, punchtype);
                    }
                }
                else if (smsProvider.smsprovider == SMS_Provider_Lookup.PINNACLE)
                {
                    var status = PINNACLE_SMS(schoolname, mobile, message, messagetemplate.ToString());
                    // log
                    Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.PINNACLE, mobile, sentby, academicyear, Log_Type, punchtype);
                    if (!status.result && !string.IsNullOrEmpty(alternamemobile))
                    {
                        status = PINNACLE_SMS(schoolname, alternamemobile, message, messagetemplate.ToString());
                        Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.SMS, SMS_Provider_Lookup.PINNACLE, alternamemobile, sentby, academicyear, Log_Type, punchtype);
                    }
                }
            }
            // send whatsapp message
            if (Convert.ToBoolean(schoolDetails.enablewhatsapp))
            {
                if (!string.IsNullOrEmpty(mobile))
                {
                    var status = Whatsapp(schoolname, messagetemplate, message, mobile).Result;
                    // log
                    Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.WHATSAPP, Whatsapp_Provider_Lookup.Telebu, mobile, sentby, academicyear, Log_Type, punchtype);
                    if (!status.result && !string.IsNullOrEmpty(alternamemobile))
                    {
                        status = Whatsapp(schoolname, messagetemplate, message, alternamemobile).Result;
                        // log
                        Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.WHATSAPP, Whatsapp_Provider_Lookup.Telebu, alternamemobile, sentby, academicyear, Log_Type, punchtype);
                    }
                }
            }
            // send email message
            if (Convert.ToBoolean(schoolDetails.enableemail))
            {
                if (!string.IsNullOrEmpty(email))
                {
                    var status = Email(schoolname, email, message);
                    Log(schoolname, studentid, message, status.result, status.message, Notification_Types_Lookup.EMAIL, "Email", email, sentby, academicyear, Log_Type, punchtype);
                }
            }
            return new NotificationResultModel { status = ResponseMessages.success, message = "Notification(s) are sent successfully." };
        }

        public void Log(string schoolname, int studentid, string message, bool status, string response, string notificationtype,
            string provider, string mobile, string sentby, string academicyear, string log_type, int punchtype)
        {
            if (log_type == Notification_Log_Type.Student)
            {
               //var _context = GetContext(schoolname);
                var student = _context.Students.Where(s => s.Id == studentid).FirstOrDefault();
                if (student == null) { return; }
                using (var context = _context)
                {
                    using (var dbContextTransaction = context.Database.BeginTransaction())
                    {
                        var commandText = @"INSERT INTO smsLog
                        (
                         cardid
                        ,sms_date
                        ,message
                        ,studentname
                        ,studentid
                        ,grno
                        ,std
                        ,div
                        ,smstime
                        ,mob
                        ,smsresponse
                        ,messagesent
                        ,smsprovider
                        ,notificationtype
                        ,sentby
                        ,academicyear
                        ,punchtype
                        ,shift
                        )
                    VALUES (
                         @cardid
                        ,@sms_date
                        ,@message
                        ,@studentname
                        ,@studentid
                        ,@grno
                        ,@std
                        ,@div
                        ,@smstime
                        ,@mob
                        ,@smsresponse
                        ,@messagesent
                        ,@smsprovider
                        ,@notificationtype
                        ,@sentby
                        ,@academicyear
                        ,@punchtype
                        ,@shift
                    )";
                        var p_cardid = new SqlParameter("@cardid", student.cardid);
                        var p_sms_date = new SqlParameter("@sms_date", DateTime.Now.ToString("yyyy/MM/dd"));
                        var p_smstime = new SqlParameter("@smstime", DateTime.Now.ToString("HH:mm"));
                        var p_message = new SqlParameter("@message", message);
                        var p_studentname = new SqlParameter("@studentname", student.fullname);
                        var p_studentid = new SqlParameter("@studentid", student.Id);
                        var p_grno = new SqlParameter("@grno", student.grno);
                        var p_std = new SqlParameter("@std", student.std);
                        var p_div = new SqlParameter("@div", student.div);
                        var p_mob = new SqlParameter("@mob", mobile);
                        var p_smsresponse = new SqlParameter("@smsresponse", response);
                        var p_messagesent = new SqlParameter("@messagesent", status);
                        var p_smsprovider = new SqlParameter("@smsprovider", provider);
                        var p_notificationtype = new SqlParameter("@notificationtype", notificationtype);
                        var p_sentby = new SqlParameter("@sentby", sentby);
                        var p_academicyear = new SqlParameter("@academicyear", academicyear);
                        var p_punctype = new SqlParameter("@punchtype", punchtype);
                        var p_shift = new SqlParameter("@shift", student.shiftname);

                        // insert
                        context.Database.ExecuteSqlRaw(commandText, p_cardid, p_sms_date, p_message, p_studentname, p_studentid,
                           p_grno, p_std, p_div, p_smstime, p_mob, p_smsresponse, p_messagesent, p_smsprovider, p_notificationtype,
                          p_sentby, p_academicyear, p_punctype, p_shift);
                        dbContextTransaction.Commit();
                    }
                }
            }
            else if (log_type == Notification_Log_Type.Staff)
            {
               // var _context = GetContext(schoolname);
                var teacher = _context.Staffs.Where(s => s.id == studentid).FirstOrDefault();
                if (teacher == null) { return; }
                using (var context = _context)
                {
                    using (var dbContextTransaction = context.Database.BeginTransaction())
                    {
                        var commandText = @"INSERT INTO smsLog
                        (
                         cardid
                        ,sms_date
                        ,message
                        ,studentname
                        ,studentid
                        ,grno
                        ,std
                        ,div
                        ,smstime
                        ,mob
                        ,smsresponse
                        ,messagesent
                        ,smsprovider
                        ,notificationtype
                        ,sentby
                        ,academicyear
                        )
                    VALUES (
                         @cardid
                        ,@sms_date
                        ,@message
                        ,@studentname
                        ,@studentid
                        ,@grno
                        ,@std
                        ,@div
                        ,@smstime
                        ,@mob
                        ,@smsresponse
                        ,@messagesent
                        ,@smsprovider
                        ,@notificationtype
                        ,@sentby
                        ,@academicyear
                    )";
                        var p_cardid = new SqlParameter("@cardid", (string.IsNullOrEmpty(teacher.cardid)) ? string.Empty : teacher.cardid);
                        var p_sms_date = new SqlParameter("@sms_date", DateTime.Now.ToString("yyyy/MM/dd"));
                        var p_smstime = new SqlParameter("@smstime", DateTime.Now.ToString("HH:mm"));
                        var p_message = new SqlParameter("@message", message);
                        var p_studentname = new SqlParameter("@studentname", teacher.fname);
                        var p_studentid = new SqlParameter("@studentid", teacher.id);
                        var p_grno = new SqlParameter("@grno", string.Empty);
                        var p_std = new SqlParameter("@std", string.Empty);
                        var p_div = new SqlParameter("@div", string.Empty);
                        var p_mob = new SqlParameter("@mob", mobile);
                        var p_smsresponse = new SqlParameter("@smsresponse", response);
                        var p_messagesent = new SqlParameter("@messagesent", status);
                        var p_smsprovider = new SqlParameter("@smsprovider", provider);
                        var p_notificationtype = new SqlParameter("@notificationtype", notificationtype);
                        var p_sentby = new SqlParameter("@sentby", sentby);
                        var p_academicyear = new SqlParameter("@academicyear", academicyear);

                        // insert
                        context.Database.ExecuteSqlRaw(commandText, p_cardid, p_sms_date, p_message, p_studentname, p_studentid,
                           p_grno, p_std, p_div, p_smstime, p_mob, p_smsresponse, p_messagesent, p_smsprovider, p_notificationtype,
                          p_sentby, p_academicyear);
                        dbContextTransaction.Commit();
                    }
                }
            }
            else if (log_type == Notification_Log_Type.PTAMember)
            {
                //var _context = GetContext(schoolname);
                var ptaMember = _context.PTAMembers.Where(s => s.id == studentid).FirstOrDefault();
                if (ptaMember == null) { return; }
                using (var context = _context)
                {
                    using (var dbContextTransaction = context.Database.BeginTransaction())
                    {
                        var commandText = @"INSERT INTO smsLog
                        (
                         cardid
                        ,sms_date
                        ,message
                        ,studentname
                        ,studentid
                        ,grno
                        ,std
                        ,div
                        ,smstime
                        ,mob
                        ,smsresponse
                        ,messagesent
                        ,smsprovider
                        ,notificationtype
                        ,sentby
                        ,academicyear
                        )
                    VALUES (
                         @cardid
                        ,@sms_date
                        ,@message
                        ,@studentname
                        ,@studentid
                        ,@grno
                        ,@std
                        ,@div
                        ,@smstime
                        ,@mob
                        ,@smsresponse
                        ,@messagesent
                        ,@smsprovider
                        ,@notificationtype
                        ,@sentby
                        ,@academicyear
                    )";
                        var p_cardid = new SqlParameter("@cardid", string.Empty);
                        var p_sms_date = new SqlParameter("@sms_date", DateTime.Now.ToString("yyyy/MM/dd"));
                        var p_smstime = new SqlParameter("@smstime", DateTime.Now.ToString("HH:mm"));
                        var p_message = new SqlParameter("@message", message);
                        var p_studentname = new SqlParameter("@studentname", ptaMember.parentname);
                        var p_studentid = new SqlParameter("@studentid", ptaMember.id);
                        var p_grno = new SqlParameter("@grno", string.Empty);
                        var p_std = new SqlParameter("@std", string.Empty);
                        var p_div = new SqlParameter("@div", string.Empty);
                        var p_mob = new SqlParameter("@mob", mobile);
                        var p_smsresponse = new SqlParameter("@smsresponse", response);
                        var p_messagesent = new SqlParameter("@messagesent", status);
                        var p_smsprovider = new SqlParameter("@smsprovider", provider);
                        var p_notificationtype = new SqlParameter("@notificationtype", notificationtype);
                        var p_sentby = new SqlParameter("@sentby", sentby);
                        var p_academicyear = new SqlParameter("@academicyear", academicyear);

                        // insert
                        context.Database.ExecuteSqlRaw(commandText, p_cardid, p_sms_date, p_message, p_studentname, p_studentid,
                           p_grno, p_std, p_div, p_smstime, p_mob, p_smsresponse, p_messagesent, p_smsprovider, p_notificationtype,
                          p_sentby, p_academicyear);
                        dbContextTransaction.Commit();
                    }
                }
            }
            else if (log_type == Notification_Log_Type.BusStudent)
            {
               // var _context = GetContext(schoolname);
                var busStudent = _context.BusStudents.Where(s => s.id == studentid).FirstOrDefault();
                if (busStudent == null) { return; }
                using (var context = _context)
                {
                    using (var dbContextTransaction = context.Database.BeginTransaction())
                    {
                        var commandText = @"INSERT INTO smsLog
                        (
                         cardid
                        ,sms_date
                        ,message
                        ,studentname
                        ,studentid
                        ,grno
                        ,std
                        ,div
                        ,smstime
                        ,mob
                        ,smsresponse
                        ,messagesent
                        ,smsprovider
                        ,notificationtype
                        ,sentby
                        ,academicyear
                        )
                    VALUES (
                         @cardid
                        ,@sms_date
                        ,@message
                        ,@studentname
                        ,@studentid
                        ,@grno
                        ,@std
                        ,@div
                        ,@smstime
                        ,@mob
                        ,@smsresponse
                        ,@messagesent
                        ,@smsprovider
                        ,@notificationtype
                        ,@sentby
                        ,@academicyear
                    )";
                        var p_cardid = new SqlParameter("@cardid", string.Empty);
                        var p_sms_date = new SqlParameter("@sms_date", DateTime.Now.ToString("yyyy/MM/dd"));
                        var p_smstime = new SqlParameter("@smstime", DateTime.Now.ToString("HH:mm"));
                        var p_message = new SqlParameter("@message", message);
                        var p_studentname = new SqlParameter("@studentname", busStudent.studentname);
                        var p_studentid = new SqlParameter("@studentid", busStudent.id);
                        var p_grno = new SqlParameter("@grno", busStudent.grno);
                        var p_std = new SqlParameter("@std", string.Empty);
                        var p_div = new SqlParameter("@div", string.Empty);
                        var p_mob = new SqlParameter("@mob", mobile);
                        var p_smsresponse = new SqlParameter("@smsresponse", response);
                        var p_messagesent = new SqlParameter("@messagesent", status);
                        var p_smsprovider = new SqlParameter("@smsprovider", provider);
                        var p_notificationtype = new SqlParameter("@notificationtype", notificationtype);
                        var p_sentby = new SqlParameter("@sentby", sentby);
                        var p_academicyear = new SqlParameter("@academicyear", academicyear);

                        // insert
                        context.Database.ExecuteSqlRaw(commandText, p_cardid, p_sms_date, p_message, p_studentname, p_studentid,
                           p_grno, p_std, p_div, p_smstime, p_mob, p_smsresponse, p_messagesent, p_smsprovider, p_notificationtype,
                          p_sentby, p_academicyear);
                        dbContextTransaction.Commit();
                    }
                }
            }
        }

        //public SMSAppDBContext GetContext(string schoolname)
        //{
        //    return DBContextFactory.Create(schoolname);
        //}

        private NotificationResultModel PINNACLE_SMS(string schoolname, string phoneno, string message, string templateid)
        {
           // var _context = GetContext(schoolname);
            var smsProvider = _context.SmsSettings.Where(s => s.isactive == true && s.smsprovider == SMS_Provider_Lookup.PINNACLE).FirstOrDefault();
            if (smsProvider != null)
            {
                try
                {
                    string customContent = "{\r\n\"sender\": \"" + smsProvider.senderid + "\",\r\n\"message\": [\r\n{\r\n\"number\": \"" + phoneno + "\",\r\n\"text\": \"" + message + "\"\r\n}\r\n    ],\r\n\"messagetype\": \"TXT\",\r\n\"dlttempid\": \"" + templateid + "\"\r\n}";
                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Post, smsProvider.smsurl);
                    request.Headers.Add("apikey", smsProvider.entityid);
                    var content = new StringContent(customContent, null, "application/json");
                    request.Content = content;
                    //to create ssl/tls secure channel
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = (snder, cert, chain, error) => true;
                    using (HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult())
                    {
                        using (HttpContent content2 = response.Content)
                        {
                            var json = content2.ReadAsStringAsync().GetAwaiter().GetResult();
                            return new NotificationResultModel { result = true, message = json };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new NotificationResultModel { result = false, message = ex.Message };
                }
            }
            else
                return new NotificationResultModel { result = false, message = "No Settings found for SMS" };
        }

        private async Task<NotificationResultModel> SMS_COUNTRY_SMS(string schoolname, string phoneno, string message)
        {
            //var _context = GetContext(schoolname);
            var smsProvider = _context.SmsSettings.Where(s => s.isactive == true && s.smsprovider == SMS_Provider_Lookup.SMSCountry).FirstOrDefault();
            if (smsProvider != null)
            {
                try
                {
                    var baseAddress = new Uri(smsProvider.smsurl??string.Empty);
                    using (var httpClient = new HttpClient { BaseAddress = baseAddress })
                    {
                        using (var content = new StringContent("{  'Text': '" + message + "',  'Number': '" + phoneno + "',  'SenderId': '" + smsProvider.senderid + "',  'DRNotifyUrl': '',  'DRNotifyHttpMethod' : 'POST',  'Tool': 'API'}", System.Text.Encoding.Default, "application/json"))
                        {
                            using (var response = await httpClient.PostAsync("SMSes/", content))
                            {
                                string responseData = await response.Content.ReadAsStringAsync();
                                return new NotificationResultModel { result = true, message = responseData };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new NotificationResultModel { result = false, message = ex.Message };
                }
            }
            else
                return new NotificationResultModel { result = false, message = "No Settings found for SMS" };
        }

        private async Task<NotificationResultModel> NIMBUS_BIZ_SMS(string schoolname, string phoneno, string message, string templateid)
        {
            //var _context = GetContext(schoolname);
            var smsProvider = _context.SmsSettings.Where(s => s.isactive == true && s.smsprovider == SMS_Provider_Lookup.NimbusBizSMS).FirstOrDefault();
            if (smsProvider != null)
            {
                try
                {
                    string urlformat = String.Format(smsProvider.smsurl + "?UserID={0}&Password={1}&SenderID={2}&Phno={3}&Msg={4}&EntityID={5}&TemplateID={6}&FlashMsg=0",
                                                        smsProvider.smsuser,
                                                        smsProvider.smspassword,
                                                        smsProvider.senderid,
                                                        phoneno,
                                                        message,
                                                        smsProvider.entityid,
                                                        templateid);
                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Post, urlformat);
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();

                    string response1 = await response.Content.ReadAsStringAsync();

                    dynamic res = JsonConvert.DeserializeObject(response1);

                    if (res.Status == "OK")
                        return new NotificationResultModel { result = true, message = res.ToString() };
                    else
                        return new NotificationResultModel { result = false, message = res.ToString() };

                }
                catch (Exception ex)
                {
                    return new NotificationResultModel { result = false, message = ex.Message };
                }
            }
            else
                return new NotificationResultModel { result = false, message = "No Settings found for SMS" };
        }

        private NotificationResultModel Email(string schoolname, string emailto, string message)
        {
           // var _context = GetContext(schoolname);
            var emailProvider = _context.EmailSettings.Where(s => s.isactive == true).FirstOrDefault();
            if (emailProvider != null)
            {
                try
                {
                    MailMessage mailmessage = new MailMessage(emailProvider.email, emailto);
                    mailmessage.Subject = "Message from - " + schoolname;
                    mailmessage.Body = message; //your mail body

                    SmtpClient smtpclient = new SmtpClient(emailProvider.smtpserver, Convert.ToInt16(emailProvider.port));
                    smtpclient.Credentials = new System.Net.NetworkCredential()
                    {
                        UserName = emailProvider.email,
                        Password = emailProvider.password
                    };
                    smtpclient.EnableSsl = true;
                    smtpclient.Send(mailmessage);
                    return new NotificationResultModel { result = true, message = "Mail Sent Successfully" };
                }
                catch (Exception ex)
                {
                    return new NotificationResultModel { result = false, message = ex.Message };
                }
            }
            else
                return new NotificationResultModel { result = false, message = "No Settings found for Email" };
        }

        private async Task<NotificationResultModel> Whatsapp(string schoolname, string templatename, string message, string mobileno)
        {
           // var _context = GetContext(schoolname);
            var whatsappProvider = _context.WhatsappSettings.Where(s => s.isactive == true && s.defaultsender).FirstOrDefault();
            if (whatsappProvider != null)
            {
                try
                {
                    templatename = "alerttemperature";
                    message = message.Replace("\"", "'");
                    string responseFromServer = "";
                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Post, whatsappProvider.url);
                    request.Headers.Add("Authorization", "Basic " + whatsappProvider.authrization);
                    request.Content = new StringContent("{\"payload\":{\"name\":\"" + templatename + "\",\"components\":[{\"type\":\"body\",\"parameters\":[{\"type\":\"text\",\"text\":\"" + message + "\"}]}],\"language\":{ \"code\":\"en_US\",\"policy\":\"deterministic\"},\"namespace\":\"" + whatsappProvider.namespacecode + "\"},\"phoneNumber\":\"" + mobileno + "\"}\"", null, "application/json");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = (snder, cert, chain, error) => true;
                    var response = await client.SendAsync(request);
                    responseFromServer = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(responseFromServer))
                    {
                        // dynamic responsejson = JsonConvert.DeserializeObject(responseFromServer);
                        if (!string.IsNullOrEmpty(responseFromServer) && responseFromServer.Contains("1000"))
                        {
                            // return "ok";
                            return new NotificationResultModel { result = true, message = responseFromServer };
                        }
                        else
                        {
                            // return responsejson.status.desc;
                            return new NotificationResultModel { result = false, message = responseFromServer };
                        }
                    }
                    return new NotificationResultModel { result = false, message = "error" };
                }
                catch (Exception ex)
                {
                    return new NotificationResultModel { result = false, message = ex.Message };
                }
            }
            else
                return new NotificationResultModel { result = false, message = "No Settings found for Whatsapp" };
        }

    }
}
