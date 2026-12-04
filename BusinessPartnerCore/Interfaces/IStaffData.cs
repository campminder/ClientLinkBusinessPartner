using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// The Staff Hire Data interface
    /// </summary>
    public interface IStaffData {
        #region PROPERTIES


        #region REQUIRED
        string UniqueKey { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        CMinder.BusinessPartnerCore.Gender Gender { get; set; }
        DateTime DOB { get; set; }
        string Birthplace { get; set; }
        string Citizenship { get; set; }
        string Address1 { get; set; }
        string City { get; set; }
        bool IsStateProvinceRequired { get; set; }
        /// <summary>
        /// Optional for certain international addresses based on the property 'IsStateProvinceRequired'.
        /// </summary>
        string StateProvince { get; set; }
        bool IsPostalCodeRequired { get; set; }
        /// <summary>
        /// Optional for certain international addresses based on the property 'IsPostalCodeRequired'.
        /// </summary>
        string PostalCode { get; set; }
        string Country { get; set; }
        string Email { get; set; }
        string AgencyMemberNumber { get; set; }
        #endregion


        #region OPTIONAL
        string Address2 { get; set; }
        string MiddleInitial { get; set; }
        string NickName { get; set; }

        string NationalID { get; set; } //SSN
        string LicenseState { get; set; }
        string LicenseNumber { get; set; }

        string PermanentPhone { get; set; }
        string SchoolPhone { get; set; }
        string CellPhone { get; set; }
        string WorkPhone { get; set; }
        string OtherPhone { get; set; }
        string Email2 { get; set; }
        DateTime HireDate { get; set; }
        string OccupationYearAtSchool { get; set; }
        DateTime EmploymentStartDate { get; set; }
        DateTime EmploymentEndDate { get; set; }

        string School { get; set; }
        string SchoolAddress1 { get; set; }
        string SchoolAddress2 { get; set; }
        string SchoolCity { get; set; }
        string SchoolState { get; set; }
        string SchoolPostalCode { get; set; }
        string SchoolCountry { get; set; }

        string Major { get; set; }
        string SpringBreak { get; set; }
        string SummerBreak { get; set; }
        DateTime GraduationDate { get; set; }
        string ExtracurricularActivities { get; set; }
        string Career { get; set; }
        CMinder.BusinessPartnerCore.MaritalStatus MaritalStatus { get; set; }
        string BaseSalary { get; set; }
        string AgencyFee { get; set; }
        string SpecialTerms { get; set; }
        bool ArrestRecord { get; set; }
        bool DUIRecord { get; set; }
        bool ChildAbuseRecord { get; set; }
        bool Smoking { get; set; }
        bool SmallCraftAbility { get; set; }
        DateTime CPRExpiration { get; set; }
        DateTime FirstAidExpiration { get; set; }
        DateTime LifeguardExpiration { get; set; }
        DateTime WSIExpiration { get; set; }
        string Height { get; set; }
        string Weight { get; set; }
        DateTime WildernessEMTExpiration { get; set; }
        DateTime RopesExpiration { get; set; }
        DateTime CanoeingExpiration { get; set; }
        DateTime SailingExpiration { get; set; }
        string MilitaryExperience { get; set; }
        string ForeignLanguages { get; set; }
        string MusicalInstruments { get; set; }
        #endregion


#endregion


        #region METHODS

        /// <summary>
        /// Validates this object. This method is called on CampMinder's servers after the object has been instantiated from the transmitted staff data.
        /// </summary>
        /// <returns>null when successful otherwise IResult with details.</returns>
        IResult Validate();

        #endregion
    }
}