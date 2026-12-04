using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Text;

public partial class Default : System.Web.UI.Page {
    protected void Page_Load(object sender, EventArgs e) {

    }
    protected void btnStaffHire_Click(object sender, EventArgs e) {
        CMinder.BusinessPartnerCore.StaffDataContainer staffDataContainer = this.GetStaffDataContainer();
        this.txtStaffDataContainer.Text = staffDataContainer.XmlStringGet();

        try {
            CMinder.BusinessPartnerCore.IResponseObject responseObject = CMinder.CMClientLink.Handler.StaffHire(staffDataContainer.XmlGet());

            StringBuilder sbResponse = new StringBuilder();
            sbResponse.Append(string.Concat("Status: ", responseObject.Status, Environment.NewLine));
            sbResponse.Append(string.Concat("Details: ", responseObject.Details, Environment.NewLine));
            this.txtResponseObject.Text = string.Concat(sbResponse.ToString());
        }
        catch (Exception ex) {
            //CMinder.CMClientLink.Utility.ConnectionResponse(this.Context, false, ex.Message);
            this.txtResponseObject.Text = string.Concat(ex.Message, ex.StackTrace.ToString());
        }
    }
    protected void btnDisconnect_Click(object sender, EventArgs e) {
        try {
            int clientID = 153;
            string token = Guid.NewGuid().ToString();
            string partnerClientId = "2";
            CMinder.BusinessPartnerCore.IResponseObject responseObject = CMinder.CMClientLink.Handler.Disconnect(clientID, token, partnerClientId);

            StringBuilder sbResponse = new StringBuilder();
            sbResponse.Append(string.Concat("Status: ", responseObject.Status, Environment.NewLine));
            sbResponse.Append(string.Concat("Details: ", responseObject.Details, Environment.NewLine));
        } catch (Exception ex) {
            CMinder.CMClientLink.Utility.ConnectionResponse(this.Context, false, ex.Message);
        }
    }
    protected CMinder.BusinessPartnerCore.StaffDataContainer GetStaffDataContainer() {
        CMinder.BusinessPartnerCore.StaffDataContainer staffDataContainer  = new CMinder.BusinessPartnerCore.StaffDataContainer();
        staffDataContainer.CMClientID = 153;
        staffDataContainer.Token = "5645c06f-ebda-4ad3-b167-fbd1671b2afe";
        staffDataContainer.PartnerClientID = "4325";

        List<CMinder.BusinessPartnerCore.StaffData> staffDataList = new List<CMinder.BusinessPartnerCore.StaffData>();
        
        CMinder.BusinessPartnerCore.StaffData staffData = new CMinder.BusinessPartnerCore.StaffData();
        //REQUIRED FIELDS
        staffData.UniqueKey = "3004";
        staffData.FirstName = "XX";
        staffData.LastName = "Hasangjekaj";
        staffData.Gender = CMinder.BusinessPartnerCore.Gender.Male;
        staffData.DOB = DateTime.Parse("12/28/1978");
        staffData.Birthplace = "Plav";
        staffData.Citizenship = "United States";        
        staffData.Address1 = "2955 Glenwood Dr";
        staffData.Address2 = "#208";
        staffData.City = "Boulder";
        staffData.StateProvince = "Colorado";
        staffData.PostalCode = "80303";
        staffData.Country = "United States";
        staffData.Email = "jah3001@campminder.com";
        //staffData.LeadSource = "Little bird told me";
        staffData.AgencyMemberNumber = "666";

        //OPTIONAL FIELDS
        staffData.MiddleInitial = "G";
        staffData.NickName = "Gjani";
        staffData.NationalID = "000-00-0000";
        staffData.LicenseState = "Colorado";
        staffData.LicenseNumber = "999-99-9";

        staffDataList.Add(staffData);

        staffData = new CMinder.BusinessPartnerCore.StaffData();
        //REQUIRED FIELDS
        staffData.UniqueKey = "3005";
        staffData.FirstName = "YY";
        staffData.LastName = "Hasangjekaj";
        staffData.Gender = CMinder.BusinessPartnerCore.Gender.Male;
        staffData.DOB = DateTime.Parse("03/24/1983");
        staffData.Birthplace = "Boulder";
        staffData.Citizenship = "United States";
        staffData.Address1 = "2955 Glenwood Dr";
        staffData.Address2 = "#208";
        staffData.City = "Boulder";
        staffData.StateProvince = "Colorado";
        staffData.PostalCode = "80303";
        staffData.Country = "United States";
        staffData.Email = "jah3002@campminder.com";
        //staffData.LeadSource = "Little bird told me";
        staffData.AgencyMemberNumber = "999";

        //OPTIONAL FIELDS
        staffData.MiddleInitial = "G";
        staffData.NickName = "Gjani";
        staffData.NationalID = "111-11-1111";
        staffData.LicenseState = "Colorado";
        staffData.LicenseNumber = "666-66-6";

        staffDataList.Add(staffData);

        staffData = new CMinder.BusinessPartnerCore.StaffData();
        //REQUIRED FIELDS
        staffData.UniqueKey = "3006";
        staffData.FirstName = "ZZ";
        staffData.LastName = "Hasangjekaj";
        staffData.Gender = CMinder.BusinessPartnerCore.Gender.Male;
        staffData.DOB = DateTime.Parse("03/24/1983");
        staffData.Birthplace = "Plav";
        staffData.Citizenship = "United States";
        staffData.Address1 = "2955 Glenwood Dr";
        staffData.Address2 = "#208";
        staffData.City = "Boulder";
        staffData.StateProvince = "Colorado";
        staffData.PostalCode = "80303";
        staffData.Country = "United States";
        staffData.Email = "jah3003@campminder.com";
        //staffData.LeadSource = "Little bird told me";
        staffData.AgencyMemberNumber = "999";

        //OPTIONAL FIELDS
        staffData.MiddleInitial = "L";
        staffData.NickName = "Davey";
        staffData.NationalID = "111111111";
        staffData.LicenseState = "aaaa";
        staffData.LicenseNumber = "45687";
        staffData.PermanentPhone = "444-444-5555";
        staffData.SchoolPhone = "444-444-5555";
        staffData.CellPhone = "444-444-5555";
        staffData.WorkPhone = "444-444-5555";
        staffData.OtherPhone = "444-444-5555";
        staffData.Email2 = "me@him.com";
        staffData.HireDate = DateTime.Parse("01/10/1999");
        staffData.OccupationYearAtSchool = "test";
        staffData.EmploymentStartDate = DateTime.Parse("01/10/1999");
        staffData.EmploymentEndDate = DateTime.Parse("01/10/1999");
        staffData.School = "test";
        staffData.SchoolAddress1 = "test";
        staffData.SchoolAddress2 = "test";
        staffData.SchoolCity = "test";
        staffData.SchoolState = "test";
        staffData.SchoolPostalCode = "22556";
        staffData.SchoolCountry = "test";
        staffData.Major = "test";
        staffData.SpringBreak = "test";
        staffData.SummerBreak = "test";
        staffData.GraduationDate = DateTime.Parse("01/10/1999");
        staffData.ExtracurricularActivities = "test";
        staffData.Career = "test";
        staffData.MaritalStatus = CMinder.BusinessPartnerCore.MaritalStatus.Single;
        staffData.BaseSalary = "23000";
        staffData.AgencyFee = "500";
        staffData.SpecialTerms = "test";
        staffData.ArrestRecord = false;
        staffData.DUIRecord = false;
        staffData.ChildAbuseRecord = false;
        staffData.Smoking = true;
        staffData.SmallCraftAbility = true;
        staffData.CPRExpiration = DateTime.Parse("01/10/1999");
        staffData.FirstAidExpiration = DateTime.Parse("01/10/1999");
        staffData.LifeguardExpiration = DateTime.Parse("01/10/1999");
        staffData.WSIExpiration = DateTime.Parse("01/10/1999");
        staffData.Height = "70";
        staffData.Weight = "160";
        staffData.WildernessEMTExpiration = DateTime.Parse("01/10/1999");
        staffData.RopesExpiration = DateTime.Parse("01/10/1999");
        staffData.CanoeingExpiration = DateTime.Parse("01/10/1999");
        staffData.SailingExpiration = DateTime.Parse("01/10/1999");
        staffData.MilitaryExperience = "test";
        staffData.ForeignLanguages = "test";
        staffData.MusicalInstruments = "test";
        staffDataList.Add(staffData);

        staffDataContainer.StaffDataArray = staffDataList.ToArray(); 
        
        return staffDataContainer;
    }
}