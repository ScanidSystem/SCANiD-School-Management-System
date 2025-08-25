using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Lookups
{
    public class Notification_Types_Lookup
    {
        public const string SMS = "SMS";
        public const string WHATSAPP = "WHATSAPP";
        public const string EMAIL = "EMAIL";
    }

    public class Notification_Log_Type
    {
        public const string Student = "Student";
        public const string Staff = "Staff";
        public const string PTAMember = "PTAMember";
        public const string BusStudent = "BusStudent";
    }
}
