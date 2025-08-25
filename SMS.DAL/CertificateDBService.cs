using Microsoft.Data.SqlClient;
using SCANiD.DataSetxsd;
using SMS.DAL.Interfaces;
using SMS.DataTransfer.Models.DataSetXsds.Certificates;
using SMS.DataTransfer.Models.DataSetXsds.Notifications;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.DAL
{
    public class CertificateDBService : BaseDBService, ICertificateDBService
    {
        public DataTable GetBonafideDetails(int BonafideId)
        {
            string query = @"Select Top 1 b.serialno,b.cardid,b.grno,b.Lname as surname,b.fname as studentname,b.mname as fathername," +
                           "b.mothername,b.religion,b.caste,b.subcaste,b.nationality,Convert(nvarchar(10),Cast(b.dob as Date),103)" +
                           " as dateofbirth,b.placeofbirth,b.saralid,b.aadharcard as aadharno,b.shiftname,b.std,b.div,(b.Lname +' " +
                           "'+b.fname+' '+b.mname+' '+b.mothername) as fullname,fa.receiptname as schoolname,b.academicyear,b.dobwords," +
                           "Convert(nvarchar(10),Cast(b.issuedate as Date),103) as issuedate " +
                           "From bonafide b left join FeesAccounts as fa on fa.accountname=b.accountname where b.id = '" + BonafideId + "'";
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter(query, con);
            Bonafideds bonafideds = new Bonafideds();
            adap.Fill(bonafideds);
            return bonafideds.Tables[1];
        }

        public DataTable GetLeavingCertificateDetails(int LeavingCertificateId)
        {
            //string query = "Select (LCNo) as LCNo,Cardid,Grno,Lname as [Surname],Fname as [Studentname],Mname as [Fathername],Mothername,Religion,Caste,Nationality,CONVERT(VARCHAR(10),Cast(dob as Date), 103) as [DateofBirth],PlaceofBirth,Lastschool,CONVERT(VARCHAR(10),Cast(DOA as Date), 103) as [DateofAdmission],Progress,CONVERT(VARCHAR(10),Cast(DateofLeaving as Date), 103) as DateofLeaving,stdstudying as [Stdstudying],Reasonforleaving,saralid,aadharcard as [aadharno],Subcaste,birthtaluka as [taluka],birthdistrict as [district],birthstate as [state],birthcountry as [country],dobwords,admissionstd,conduct,remark,mothertongue,photopath " +
            //                    "From LeavingCertificate where id='" + LeavingCertificateId + "';";

            string query = "Select (LCNo) as LCNo,Cardid,Grno,Lname as [Surname],Fname as [Studentname],Mname as [Fathername],Mothername,Religion,Caste,Nationality,CONVERT(VARCHAR(10),Cast(dob as Date), 103) as [DateofBirth],PlaceofBirth,Lastschool,CONVERT(VARCHAR(10),Cast(DOA as Date), 103) as [DateofAdmission],Progress,DateofLeaving ,stdstudying as [Stdstudying],Reasonforleaving,saralid,aadharcard as [aadharno],Subcaste,birthtaluka as [taluka],birthdistrict as [district],birthstate as [state],birthcountry as [country],dobwords,admissionstd,conduct,remark,mothertongue,photopath " +
                                "From LeavingCertificate where id='" + LeavingCertificateId + "';";
            SqlConnection con = new SqlConnection(connectionstring);
            SqlDataAdapter adap = new SqlDataAdapter(query, con);
            Leavingds bonafideds = new Leavingds();
            adap.Fill(bonafideds);
            return bonafideds.Tables[1];
        }
    }
}
