using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using SMS.EF;
using SMS.Models.Database.Masters;
using SMS.Models.Database.Users;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Users;
using System.Web.Mvc;
using System.Web.Providers.Entities;

namespace SMS.Data
{
    public class Usercredentials
    {
        //private readonly SMSAppDBContext context;
        //public Usercredentials(SMSAppDBContext _context)
        //{
        //    context = _context;
        //}

       
        //public void Usercreate(SMSAppDBContext context)
        //{
        //    if (!context.Users.Any() && !context.organizationMaster.Any())
        //    {
        //        // Create default organization
        //        var organization = new  OrganizationMasterModel()
        //        {
        //            Name = "Scanid System Pvt Ltd.",
        //            Code="SCAN001",
        //            OrgId=1,
        //            Org_Type="PVT",
        //            Registration_no="10091234",
        //            Tax_no= "27ABCDE1234F1Z8",
        //            Email= "satishkadam@scanidsystems.com",
        //            Pincode="400025",
        //            Website= "https://scanidsystems.com/",
        //            Status=true,
        //            Contact_Person= "+91-9892006907",
        //            Address_Line1 = "3, Vishwaraja Darshan, Dr. Samant Marg, Opp. Railway Station - Elphinstone West, Mumbai - 400 013",
                    
        //        };
        //        context.organizationMaster.Add(organization);
        //        context.SaveChanges();

        //        // Create default Super Admin user
        //        var adminUser = new UserModel
        //        {
        //            personname = "Admin",
        //            contact = "+91-9892006907",
        //            RoleId = 1, // ⚠️ Hash this if you're using Identity
        //            password = "Admin@123",
        //            UserId = "Admin",
        //            emailid = "satishkadam@scanidsystems.com",
        //            OrgId = organization.Id,
        //        };

        //        context.Users.Add(adminUser);
        //        context.SaveChanges();
        //    }
        //}
        

        
    }
}
