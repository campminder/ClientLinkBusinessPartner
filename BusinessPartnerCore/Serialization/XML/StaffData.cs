using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    public class StaffData : IStaffData {
        #region CONSTANTS
        private const string XML_ELEMENT_NAME = "staffData";
        #endregion

        #region VARIABLES
        private System.Xml.XmlElement _xmlElement = null;
        private Versioning.ObjectVersion _returnObjectVersion = Versioning.LatestVersionGet();


        #region REQUIRED
        private string _uniqueKey;
        private string _firstName;
        private string _lastName;
        private Gender _gender;
        private DateTime _dob;
        private string _birthPlace;
        private string _citizenship;
        private string _address1;
        private string _city;
        private bool _isStateProvinceRequired = false;
        private string _stateProvince;
        private bool _isPostalCodeRequired = false;
        private string _postalCode;
        private string _country;
        private string _email;
        private string _agencyMemberNumber;
        #endregion REQUIRED


        #region OPTIONAL
        private string _address2;
        private string _middleInitial;
        private string _nickName;
        private string _nationalID;
        private string _licenseState;
        private string _licenseNumber;
        private string _permanentPhone;
        private string _schoolPhone;
        private string _cellPhone;
        private string _workPhone;
        private string _otherPhone;
        private string _email2;
        private DateTime _hireDate;
        private string _occupationYearAtSchool;
        private DateTime _employmentStartDate;
        private DateTime _employmentEndDate;
        private string _school;
        private string _schoolAddress1;
        private string _schoolAddress2;
        private string _schoolCity;
        private string _schoolState;
        private string _schoolPostalCode;
        private string _schoolCountry;
        private string _major;
        private string _springBreak;
        private string _summerBreak;
        private DateTime _graduationDate;
        private string _extracurricularActivities;
        private string _career;
        private MaritalStatus _maritalStatus;
        private string _baseSalary;
        private string _agencyFee;
        private string _specialTerms;
        private bool _arrestRecord;
        private bool _duiRecord;
        private bool _childAbuseRecord;
        private bool _smoking;
        private bool _smallCraftAbility;
        private DateTime _cprExpiration;
        private DateTime _firstAidExpiration;
        private DateTime _lifeguardExpiration;
        private DateTime _wsiExpiration;
        private string _height;
        private string _weight;
        private DateTime _wildernessEMTExpiration;
        private DateTime _ropesExpiration;
        private DateTime _canoeingExpiration;
        private DateTime _sailingExpiration;
        private string _militaryExperience;
        private string _foreignLanguages;
        private string _musicalInstruments;
        #endregion OPTIONAL
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Initializes a new instance of the <see cref="StaffData"/> class.
        /// </summary>
        public StaffData() {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="StaffData"/> class.
        /// </summary>
        /// <param name="xmlElement">The XML element.</param>
        public StaffData(System.Xml.XmlElement xmlElement) {
            this._xmlElement = xmlElement;
            this.MapToLatestVersion(xmlElement);
        }
        #endregion

        #region UTILITY FUNCTIONS
        /// <summary>
        /// Validates this object. This method is called on CampMinder's servers after the object has been instantiated from the transmitted staff data.
        /// </summary>
        /// <returns>null when successful otherwise IResult with details.</returns>
        public IResult Validate() {
            StringBuilder errorDetails = new StringBuilder();
            if (string.IsNullOrEmpty(this.UniqueKey)) {
                errorDetails.AppendLine("No Unique ID");
            }
            if (string.IsNullOrEmpty(this.FirstName)) {
                errorDetails.AppendLine("No First Name");
            }
            if (string.IsNullOrEmpty(this.LastName)) {
                errorDetails.AppendLine("No Last Name");
            }
            if (this.Gender == Gender.Undefined) {
                errorDetails.AppendLine("No Gender");
            }
            if (this.DOB == DateTime.MinValue) {
                errorDetails.AppendLine("No Date of Birth");
            }
            if (string.IsNullOrEmpty(this.Birthplace)) {
                errorDetails.AppendLine("No Birth Place");
            }
            if (string.IsNullOrEmpty(this.Citizenship)) {
                errorDetails.AppendLine("No Citizenship");
            }
            if (string.IsNullOrEmpty(this.Address1)) {
                errorDetails.AppendLine("No Address 1");
            }
            if (string.IsNullOrEmpty(this.City)) {
                errorDetails.AppendLine("No City");
            }
            if (this.IsStateProvinceRequired && string.IsNullOrEmpty(this.StateProvince)) {
                errorDetails.AppendLine("No State or Province");
            }
            if (this.IsPostalCodeRequired && string.IsNullOrEmpty(this.PostalCode)) {
                errorDetails.AppendLine("No Postal Code");
            }
            if (string.IsNullOrEmpty(this.Country)) {
                errorDetails.AppendLine("No Country");
            }
            if (string.IsNullOrEmpty(this.Email)) {
                errorDetails.AppendLine("No Email");
            }
            if (string.IsNullOrEmpty(this.AgencyMemberNumber)) {
                errorDetails.AppendLine("No Agency Member Number");
            }

            // Return
            if (errorDetails.Length > 0) {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Concat("UniqueKey: ", this.UniqueKey));
                sb.AppendLine(string.Concat("AgencyMemberNumber: ", this.AgencyMemberNumber));
                sb.AppendLine(string.Concat("LastName: ", this.LastName));
                sb.AppendLine(string.Concat("FirstName: ", this.FirstName));
                sb.AppendLine(string.Concat(System.Environment.NewLine, errorDetails.ToString()));

                return new Result(StaffHireResultCode.ErrorWhileSaving, new ErrorObject(this.UniqueKey, sb.ToString()));
            }
            return null;
        }
        /// <summary>
        /// Maps Staff Data XML to latest version.
        /// </summary>
        /// <param name="xmlElement">The XML element.</param>
        private void MapToLatestVersion(System.Xml.XmlElement xmlElement) {
            this._returnObjectVersion = Versioning.ObjectVersion.Undefined;

            // Map to latest version
            if (this._xmlElement != null) {
                string propertyInnerText = string.Empty;

                if (xmlElement.Attributes[Versioning.VersionKey] != null) {
                    this._returnObjectVersion = (Versioning.ObjectVersion)int.Parse(xmlElement.Attributes[Versioning.VersionKey].Value);
                }

                if (this._returnObjectVersion == Versioning.ObjectVersion.Undefined)
                    throw new ApplicationException("Version property not set.");

                switch (this._returnObjectVersion) {
                    case Versioning.ObjectVersion.v1:
                        #region REQUIRED FIELDS
                        propertyInnerText = this.GetPropertyInnerText("uniqueKey");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.UniqueKey = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("firstName");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.FirstName = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("lastName");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.LastName = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("gender");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Gender = (Gender)int.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("dob");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.DOB = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("birthPlace");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Birthplace = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("citizenship");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Citizenship = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("address1");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Address1 = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("city");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.City = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("isStateProvinceRequired");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.IsStateProvinceRequired = bool.Parse(propertyInnerText); } catch { this.IsStateProvinceRequired = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("stateProvince");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.StateProvince = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("isPostalCodeRequired");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.IsPostalCodeRequired = bool.Parse(propertyInnerText); } catch { this.IsPostalCodeRequired = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("postalCode");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.PostalCode = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("country");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Country = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("email");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Email = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("agencyMemberNumber");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.AgencyMemberNumber = propertyInnerText;
                        }
                        #endregion


                        #region OPTIONAL FIELDS
                        propertyInnerText = this.GetPropertyInnerText("address2");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Address2 = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("middleInitial");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.MiddleInitial = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("nickName");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.NickName = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("nationalID");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.NationalID = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("licenseState");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.LicenseState = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("licenseNumber");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.LicenseNumber = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("permanentPhone");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.PermanentPhone = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolPhone");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolPhone = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("cellPhone");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.CellPhone = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("workPhone");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.WorkPhone = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("otherPhone");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.OtherPhone = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("email2");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Email2 = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("hireDate");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.HireDate = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("occupationYearAtSchool");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.OccupationYearAtSchool = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("employmentStartDate");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.EmploymentStartDate = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("employmentEndDate");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.EmploymentEndDate = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("school");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.School = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolAddress1");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolAddress1 = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolAddress2");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolAddress2 = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolCity");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolCity = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolState");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolState = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolPostalCode");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolPostalCode = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("schoolCountry");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SchoolCountry = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("major");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Major = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("springBreak");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SpringBreak = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("summerBreak");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SummerBreak = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("graduationDate");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.GraduationDate = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("extracurricularActivities");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.ExtracurricularActivities = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("career");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Career = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("maritalStatus");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.MaritalStatus = (MaritalStatus)int.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("baseSalary");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.BaseSalary = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("agencyFee");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.AgencyFee = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("specialTerms");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SpecialTerms = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("arrestRecord");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.ArrestRecord = bool.Parse(propertyInnerText); } catch { this.ArrestRecord = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("duiRecord");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.DUIRecord = bool.Parse(propertyInnerText); } catch { this.DUIRecord = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("childAbuseRecord");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.ChildAbuseRecord = bool.Parse(propertyInnerText); } catch { this.ChildAbuseRecord = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("smoking");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.Smoking = bool.Parse(propertyInnerText); } catch { this.Smoking = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("smallCraftAbility");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            try { this.SmallCraftAbility = bool.Parse(propertyInnerText); } catch { this.SmallCraftAbility = false; }
                        }

                        propertyInnerText = this.GetPropertyInnerText("cprExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.CPRExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("firstAidExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.FirstAidExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("lifeguardExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.LifeguardExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("wsiExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.WSIExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("height");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Height = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("weight");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Weight = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("wildernessEMTExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.WildernessEMTExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("ropesExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.RopesExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("canoeingExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.CanoeingExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("sailingExpiration");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.SailingExpiration = DateTime.Parse(propertyInnerText);
                        }

                        propertyInnerText = this.GetPropertyInnerText("militaryExperience");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.MilitaryExperience = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("foreignLanguages");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.ForeignLanguages = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("musicalInstruments");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.MusicalInstruments = propertyInnerText;
                        }
                        #endregion
                        break;
                    default:
                        break;
                }
            }
        }
        /// <summary>
        /// Gets the Staff Data property inner text.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        private string GetPropertyInnerText(string propertyName) {
            string propertInnerText = string.Empty;
            if (this._xmlElement != null) {
                System.Xml.XmlElement propertyXmlElement = (System.Xml.XmlElement)this._xmlElement.SelectSingleNode(string.Concat("./", propertyName));
                if (propertyXmlElement != null) {
                    propertInnerText = propertyXmlElement.InnerText;
                }
            }
            return propertInnerText;
        }

        public static string ToDeliminatedSeparatedHeader(string deliminator) {
            StringBuilder data = new StringBuilder();

            data.Append(string.Concat("Status", deliminator));

            data.Append(string.Concat("Unique Key", deliminator));
            data.Append(string.Concat("First Name", deliminator));
            data.Append(string.Concat("Last Name", deliminator));
            data.Append(string.Concat("Gender", deliminator));
            data.Append(string.Concat("Date of Birth", deliminator));
            data.Append(string.Concat("Birthplace", deliminator));
            data.Append(string.Concat("Citizenship", deliminator));
            data.Append(string.Concat("Address 1", deliminator));
            data.Append(string.Concat("Address 2", deliminator));
            data.Append(string.Concat("City", deliminator));
            data.Append(string.Concat("IsStateProvinceRequired", deliminator));
            data.Append(string.Concat("State", deliminator));
            data.Append(string.Concat("IsPostalCodeRequired", deliminator));
            data.Append(string.Concat("Postal Code", deliminator));
            data.Append(string.Concat("Country", deliminator));
            data.Append(string.Concat("Email", deliminator));
            //data.Append(string.Concat("Lead Source", deliminator));
            data.Append(string.Concat("Agency Member Number", deliminator));

            data.Append(string.Concat("Middle Initial", deliminator));
            data.Append(string.Concat("Nick Name", deliminator));
            data.Append(string.Concat("National ID", deliminator));
            data.Append(string.Concat("License State", deliminator));
            data.Append(string.Concat("License Number", deliminator));
            data.Append(string.Concat("Permanent Phone", deliminator));
            data.Append(string.Concat("School Phone", deliminator));
            data.Append(string.Concat("Cell Phone", deliminator));
            data.Append(string.Concat("Work Phone", deliminator));
            data.Append(string.Concat("Email 2", deliminator));
            data.Append(string.Concat("Hire Date", deliminator));
            data.Append(string.Concat("Occupation Year At School", deliminator));
            data.Append(string.Concat("Employment Start Date", deliminator));
            data.Append(string.Concat("Employment End Date", deliminator));
            data.Append(string.Concat("School", deliminator));
            data.Append(string.Concat("School Address 1", deliminator));
            data.Append(string.Concat("School Address 2", deliminator));
            data.Append(string.Concat("School City", deliminator));
            data.Append(string.Concat("School State", deliminator));
            data.Append(string.Concat("School PostalCode", deliminator));
            data.Append(string.Concat("School Country", deliminator));
            data.Append(string.Concat("Major", deliminator));
            data.Append(string.Concat("Spring Break", deliminator));
            data.Append(string.Concat("Summer Break", deliminator));
            data.Append(string.Concat("Graduation Date", deliminator));
            data.Append(string.Concat("Extracurricular Activities", deliminator));
            data.Append(string.Concat("Career", deliminator));
            data.Append(string.Concat("Marital Status", deliminator));
            data.Append(string.Concat("Base Salary", deliminator));
            data.Append(string.Concat("Agency Fee", deliminator));
            data.Append(string.Concat("Special Terms", deliminator));
            data.Append(string.Concat("Arrest Record", deliminator));
            data.Append(string.Concat("DUI Record", deliminator));
            data.Append(string.Concat("Child Abuse Record", deliminator));
            data.Append(string.Concat("Smoking", deliminator));
            data.Append(string.Concat("Small Craft Ability", deliminator));
            data.Append(string.Concat("CPR Expiration", deliminator));
            data.Append(string.Concat("First Aid Expiration", deliminator));
            data.Append(string.Concat("Lifeguard Expiration", deliminator));
            data.Append(string.Concat("WSI Expiration", deliminator));
            data.Append(string.Concat("Height", deliminator));
            data.Append(string.Concat("Weight", deliminator));
            data.Append(string.Concat("Wilderness EMT Expiration", deliminator));
            data.Append(string.Concat("Ropes Expiration", deliminator));
            data.Append(string.Concat("Canoeing Expiration", deliminator));
            data.Append(string.Concat("Sailing Expiration", deliminator));
            data.Append(string.Concat("Military Experience", deliminator));
            data.Append(string.Concat("Foreign Languages", deliminator));
            data.Append(string.Concat("Musical Instruments"));

            return data.ToString();
        }
        public string ToDeliminatedSeparated(string deliminator) {
            return this.ToDeliminatedSeparated(deliminator, "");
        }
        public string ToDeliminatedSeparated(string deliminator, string status) {
            StringBuilder data = new StringBuilder();

            data.Append(string.Concat("\"", status, "\"", deliminator));
            data.Append(string.Concat("\"", UniqueKey, "\"", deliminator));
            data.Append(string.Concat("\"", FirstName, "\"", deliminator));
            data.Append(string.Concat("\"", LastName, "\"", deliminator));
            data.Append(string.Concat("\"", Enum.GetName(typeof(Gender), Gender), "\"", deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.DOB, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", Birthplace, "\"", deliminator));
            data.Append(string.Concat("\"", Citizenship, "\"", deliminator));
            data.Append(string.Concat("\"", Address1, "\"", deliminator));
            data.Append(string.Concat("\"", Address2, "\"", deliminator));
            data.Append(string.Concat("\"", City, "\"", deliminator));
            data.Append(string.Concat(IsStateProvinceRequired.ToString(), deliminator));
            data.Append(string.Concat("\"", StateProvince, "\"", deliminator));
            data.Append(string.Concat(IsPostalCodeRequired.ToString(), deliminator));
            data.Append(string.Concat("\"", PostalCode, "\"", deliminator));
            data.Append(string.Concat("\"", Country, "\"", deliminator));
            data.Append(string.Concat("\"", Email, "\"", deliminator));
            data.Append(string.Concat("\"", AgencyMemberNumber, "\"", deliminator));

            data.Append(string.Concat("\"", MiddleInitial, "\"", deliminator));
            data.Append(string.Concat("\"", NickName, "\"", deliminator));
            data.Append(string.Concat("\"", NationalID, "\"", deliminator));
            data.Append(string.Concat("\"", LicenseState, "\"", deliminator));
            data.Append(string.Concat("\"", LicenseNumber, "\"", deliminator));
            data.Append(string.Concat("\"", PermanentPhone, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolPhone, "\"", deliminator));
            data.Append(string.Concat("\"", CellPhone, "\"", deliminator));
            data.Append(string.Concat("\"", WorkPhone, "\"", deliminator));
            data.Append(string.Concat("\"", Email2, "\"", deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.HireDate, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", OccupationYearAtSchool, "\"", deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.EmploymentStartDate, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.EmploymentEndDate, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", School, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolAddress1, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolAddress2, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolCity, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolState, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolPostalCode, "\"", deliminator));
            data.Append(string.Concat("\"", SchoolCountry, "\"", deliminator));
            data.Append(string.Concat("\"", Major, "\"", deliminator));
            data.Append(string.Concat("\"", SpringBreak, "\"", deliminator));
            data.Append(string.Concat("\"", SummerBreak, "\"", deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.GraduationDate, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", ExtracurricularActivities, "\"", deliminator));
            data.Append(string.Concat("\"", Career, "\"", deliminator));
            data.Append(string.Concat("\"", Enum.GetName(typeof(MaritalStatus), MaritalStatus), "\"", deliminator));
            data.Append(string.Concat("\"", BaseSalary, "\"", deliminator));
            data.Append(string.Concat("\"", AgencyFee, "\"", deliminator));
            data.Append(string.Concat("\"", SpecialTerms, "\"", deliminator));
            data.Append(string.Concat(ArrestRecord.ToString(), deliminator));
            data.Append(string.Concat(DUIRecord.ToString(), deliminator));
            data.Append(string.Concat(ChildAbuseRecord.ToString(), deliminator));
            data.Append(string.Concat(Smoking.ToString(), deliminator));
            data.Append(string.Concat(SmallCraftAbility.ToString(), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.CPRExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.FirstAidExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.LifeguardExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.WSIExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", Height, "\"", deliminator));
            data.Append(string.Concat("\"", Weight, "\"", deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.WildernessEMTExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.RopesExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.CanoeingExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat(CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.SailingExpiration, true, false, 0, 0), deliminator));
            data.Append(string.Concat("\"", MilitaryExperience, "\"", deliminator));
            data.Append(string.Concat("\"", ForeignLanguages, "\"", deliminator));
            data.Append(string.Concat("\"", MusicalInstruments, "\""));

            return data.ToString();
        }

        public string XmlStringGet(XmlDocument xmlDocument) {
            return this.XmlGet(xmlDocument).OuterXml;
        }
        public XmlElement XmlGet(XmlDocument xmlDocument) {
            return XmlGet(xmlDocument, this.ReturnObjectVersion);
        }
        public string XmlStringGet(XmlDocument xmlDocument, Versioning.ObjectVersion returnObjectVersion) {
            return this.XmlGet(xmlDocument, returnObjectVersion).OuterXml;
        }
        public XmlElement XmlGet(XmlDocument xmlDocument, Versioning.ObjectVersion returnObjectVersion) {
            XmlElement xmlElement = xmlDocument.CreateElement(XML_ELEMENT_NAME);

            XmlAttribute version = xmlDocument.CreateAttribute(Versioning.VersionKey);
            version.Value = ((int)returnObjectVersion).ToString();
            xmlElement.Attributes.Append(version);

            XmlElement xmlPropertyElement = null;

            switch (returnObjectVersion) {
                case Versioning.ObjectVersion.v1:

                    #region REQUIRED FIELDS
                    if (!string.IsNullOrEmpty(this.UniqueKey)) {
                        xmlPropertyElement = xmlDocument.CreateElement("uniqueKey");
                        xmlPropertyElement.InnerText = this.UniqueKey;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.FirstName)) {
                        xmlPropertyElement = xmlDocument.CreateElement("firstName");
                        xmlPropertyElement.InnerText = this.FirstName;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.LastName)) {
                        xmlPropertyElement = xmlDocument.CreateElement("lastName");
                        xmlPropertyElement.InnerText = this.LastName;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (((int)this.Gender) > 0) {
                        xmlPropertyElement = xmlDocument.CreateElement("gender");
                        xmlPropertyElement.InnerText = ((int)this.Gender).ToString();
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.DOB > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("dob");
                        //xmlPropertyElement.InnerText = this.DOB.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.DOB, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Birthplace)) {
                        xmlPropertyElement = xmlDocument.CreateElement("birthPlace");
                        xmlPropertyElement.InnerText = this.Birthplace;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Citizenship)) {
                        xmlPropertyElement = xmlDocument.CreateElement("citizenship");
                        xmlPropertyElement.InnerText = this.Citizenship;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Address1)) {
                        xmlPropertyElement = xmlDocument.CreateElement("address1");
                        xmlPropertyElement.InnerText = this.Address1;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.City)) {
                        xmlPropertyElement = xmlDocument.CreateElement("city");
                        xmlPropertyElement.InnerText = this.City;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    xmlPropertyElement = xmlDocument.CreateElement("isStateProvinceRequired");
                    xmlPropertyElement.InnerText = this.IsStateProvinceRequired.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    if (!string.IsNullOrEmpty(this.StateProvince)) {
                        xmlPropertyElement = xmlDocument.CreateElement("stateProvince");
                        xmlPropertyElement.InnerText = this.StateProvince;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    xmlPropertyElement = xmlDocument.CreateElement("isPostalCodeRequired");
                    xmlPropertyElement.InnerText = this.IsPostalCodeRequired.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    if (!string.IsNullOrEmpty(this.PostalCode)) {
                        xmlPropertyElement = xmlDocument.CreateElement("postalCode");
                        xmlPropertyElement.InnerText = this.PostalCode;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Country)) {
                        xmlPropertyElement = xmlDocument.CreateElement("country");
                        xmlPropertyElement.InnerText = this.Country;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Email)) {
                        xmlPropertyElement = xmlDocument.CreateElement("email");
                        xmlPropertyElement.InnerText = this.Email;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.AgencyMemberNumber)) {
                        xmlPropertyElement = xmlDocument.CreateElement("agencyMemberNumber");
                        xmlPropertyElement.InnerText = this.AgencyMemberNumber;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }
                    #endregion


                    #region OPTIONAL FIELDS
                    if (!string.IsNullOrEmpty(this.Address2)) {
                        xmlPropertyElement = xmlDocument.CreateElement("address2");
                        xmlPropertyElement.InnerText = this.Address2;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.MiddleInitial)) {
                        xmlPropertyElement = xmlDocument.CreateElement("middleInitial");
                        xmlPropertyElement.InnerText = this.MiddleInitial;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.NickName)) {
                        xmlPropertyElement = xmlDocument.CreateElement("nickName");
                        xmlPropertyElement.InnerText = this.NickName;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.NationalID)) {
                        xmlPropertyElement = xmlDocument.CreateElement("nationalID");
                        xmlPropertyElement.InnerText = this.NationalID;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.LicenseState)) {
                        xmlPropertyElement = xmlDocument.CreateElement("licenseState");
                        xmlPropertyElement.InnerText = this.LicenseState;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.LicenseNumber)) {
                        xmlPropertyElement = xmlDocument.CreateElement("licenseNumber");
                        xmlPropertyElement.InnerText = this.LicenseNumber;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.PermanentPhone)) {
                        xmlPropertyElement = xmlDocument.CreateElement("permanentPhone");
                        xmlPropertyElement.InnerText = this.PermanentPhone;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolPhone)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolPhone");
                        xmlPropertyElement.InnerText = this.SchoolPhone;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.CellPhone)) {
                        xmlPropertyElement = xmlDocument.CreateElement("cellPhone");
                        xmlPropertyElement.InnerText = this.CellPhone;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.WorkPhone)) {
                        xmlPropertyElement = xmlDocument.CreateElement("workPhone");
                        xmlPropertyElement.InnerText = this.WorkPhone;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.OtherPhone)) {
                        xmlPropertyElement = xmlDocument.CreateElement("otherPhone");
                        xmlPropertyElement.InnerText = this.OtherPhone;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Email2)) {
                        xmlPropertyElement = xmlDocument.CreateElement("email2");
                        xmlPropertyElement.InnerText = this.Email2;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.HireDate > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("hireDate");
                        //xmlPropertyElement.InnerText = this.HireDate.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.HireDate, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.OccupationYearAtSchool)) {
                        xmlPropertyElement = xmlDocument.CreateElement("occupationYearAtSchool");
                        xmlPropertyElement.InnerText = this.OccupationYearAtSchool;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.EmploymentStartDate > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("employmentStartDate");
                        //xmlPropertyElement.InnerText = this.EmploymentStartDate.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.EmploymentStartDate, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.EmploymentEndDate > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("employmentEndDate");
                        //xmlPropertyElement.InnerText = this.EmploymentEndDate.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.EmploymentEndDate, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.School)) {
                        xmlPropertyElement = xmlDocument.CreateElement("school");
                        xmlPropertyElement.InnerText = this.School;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolAddress1)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolAddress1");
                        xmlPropertyElement.InnerText = this.SchoolAddress1;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolAddress2)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolAddress2");
                        xmlPropertyElement.InnerText = this.SchoolAddress2;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolCity)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolCity");
                        xmlPropertyElement.InnerText = this.SchoolCity;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolState)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolState");
                        xmlPropertyElement.InnerText = this.SchoolState;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolPostalCode)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolPostalCode");
                        xmlPropertyElement.InnerText = this.SchoolPostalCode;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SchoolCountry)) {
                        xmlPropertyElement = xmlDocument.CreateElement("schoolCountry");
                        xmlPropertyElement.InnerText = this.SchoolCountry;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Major)) {
                        xmlPropertyElement = xmlDocument.CreateElement("major");
                        xmlPropertyElement.InnerText = this.Major;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SpringBreak)) {
                        xmlPropertyElement = xmlDocument.CreateElement("springBreak");
                        xmlPropertyElement.InnerText = this.SpringBreak;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SummerBreak)) {
                        xmlPropertyElement = xmlDocument.CreateElement("summerBreak");
                        xmlPropertyElement.InnerText = this.SummerBreak;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.GraduationDate > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("graduationDate");
                        //xmlPropertyElement.InnerText = this.GraduationDate.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.GraduationDate, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.ExtracurricularActivities)) {
                        xmlPropertyElement = xmlDocument.CreateElement("extracurricularActivities");
                        xmlPropertyElement.InnerText = this.ExtracurricularActivities;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Career)) {
                        xmlPropertyElement = xmlDocument.CreateElement("career");
                        xmlPropertyElement.InnerText = this.Career;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (((int)this.MaritalStatus) > 0) {
                        xmlPropertyElement = xmlDocument.CreateElement("maritalStatus");
                        xmlPropertyElement.InnerText = ((int)this.MaritalStatus).ToString();
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.BaseSalary)) {
                        xmlPropertyElement = xmlDocument.CreateElement("baseSalary");
                        xmlPropertyElement.InnerText = this.BaseSalary;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.AgencyFee)) {
                        xmlPropertyElement = xmlDocument.CreateElement("agencyFee");
                        xmlPropertyElement.InnerText = this.AgencyFee;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.SpecialTerms)) {
                        xmlPropertyElement = xmlDocument.CreateElement("specialTerms");
                        xmlPropertyElement.InnerText = this.SpecialTerms;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    xmlPropertyElement = xmlDocument.CreateElement("arrestRecord");
                    xmlPropertyElement.InnerText = this.ArrestRecord.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    xmlPropertyElement = xmlDocument.CreateElement("duiRecord");
                    xmlPropertyElement.InnerText = this.DUIRecord.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    xmlPropertyElement = xmlDocument.CreateElement("childAbuseRecord");
                    xmlPropertyElement.InnerText = this.ChildAbuseRecord.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    xmlPropertyElement = xmlDocument.CreateElement("smoking");
                    xmlPropertyElement.InnerText = this.Smoking.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    xmlPropertyElement = xmlDocument.CreateElement("smallCraftAbility");
                    xmlPropertyElement.InnerText = this.SmallCraftAbility.ToString();
                    xmlElement.AppendChild(xmlPropertyElement);

                    if (this.CPRExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("cprExpiration");
                        //xmlPropertyElement.InnerText = this.CPRExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.CPRExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.FirstAidExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("firstAidExpiration");
                        //xmlPropertyElement.InnerText = this.FirstAidExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.FirstAidExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.LifeguardExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("lifeguardExpiration");
                        //xmlPropertyElement.InnerText = this.LifeguardExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.LifeguardExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.WSIExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("wsiExpiration");
                        //xmlPropertyElement.InnerText = this.WSIExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.WSIExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Height)) {
                        xmlPropertyElement = xmlDocument.CreateElement("height");
                        xmlPropertyElement.InnerText = this.Height;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Weight)) {
                        xmlPropertyElement = xmlDocument.CreateElement("weight");
                        xmlPropertyElement.InnerText = this.Weight;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.WildernessEMTExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("wildernessEMTExpiration");
                        //xmlPropertyElement.InnerText = this.WildernessEMTExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.WildernessEMTExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.RopesExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("ropesExpiration");
                        //xmlPropertyElement.InnerText = this.RopesExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.RopesExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.CanoeingExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("canoeingExpiration");
                        //xmlPropertyElement.InnerText = this.CanoeingExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.CanoeingExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (this.SailingExpiration > DateTime.MinValue) {
                        xmlPropertyElement = xmlDocument.CreateElement("sailingExpiration");
                        //xmlPropertyElement.InnerText = this.SailingExpiration.ToShortDateString();
                        xmlPropertyElement.InnerText = CMinder.BusinessPartnerCore.TextUtilities.ISO8601DateStringGet(this.SailingExpiration, true, false, 0, 0);
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.MilitaryExperience)) {
                        xmlPropertyElement = xmlDocument.CreateElement("militaryExperience");
                        xmlPropertyElement.InnerText = this.MilitaryExperience;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.ForeignLanguages)) {
                        xmlPropertyElement = xmlDocument.CreateElement("foreignLanguages");
                        xmlPropertyElement.InnerText = this.ForeignLanguages;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.MusicalInstruments)) {
                        xmlPropertyElement = xmlDocument.CreateElement("musicalInstruments");
                        xmlPropertyElement.InnerText = this.MusicalInstruments;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }
                    #endregion

                    break;
                default:
                    break;
            }

            return xmlElement;
        }
        #endregion

        #region PROPERTIES

        #region REQUIRED
        public Versioning.ObjectVersion ReturnObjectVersion {
            get { return _returnObjectVersion; }
            set { _returnObjectVersion = value; }
        }
        public string UniqueKey {
            get { return _uniqueKey; }
            set { _uniqueKey = value; }
        }
        public string FirstName {
            get { return _firstName; }
            set { _firstName = value; }
        }
        public string LastName {
            get { return _lastName; }
            set { _lastName = value; }
        }
        public Gender Gender {
            get { return _gender; }
            set { _gender = value; }
        }
        public DateTime DOB {
            get { return _dob; }
            set { _dob = value; }
        }
        public string Birthplace {
            get { return _birthPlace; }
            set { _birthPlace = value; }
        }
        public string Citizenship {
            get { return _citizenship; }
            set { _citizenship = value; }
        }
        public string Address1 {
            get { return _address1; }
            set { _address1 = value; }
        }
        public string City {
            get { return _city; }
            set { _city = value; }
        }
        public bool IsStateProvinceRequired {
            get { return _isStateProvinceRequired; }
            set { _isStateProvinceRequired = value; }
        }
        /// <summary>
        /// Optional for certain international addresses based on the property 'IsStateProvinceRequired'.
        /// </summary>
        public string StateProvince {
            get { return _stateProvince; }
            set { _stateProvince = value; }
        }
        public bool IsPostalCodeRequired {
            get { return _isPostalCodeRequired; }
            set { _isPostalCodeRequired = value; }
        }
        /// <summary>
        /// Optional for certain international addresses based on the property 'IsPostalCodeRequired'.
        /// </summary>
        public string PostalCode {
            get { return _postalCode; }
            set { _postalCode = value; }
        }
        public string Country {
            get { return _country; }
            set { _country = value; }
        }
        public string Email {
            get { return _email; }
            set { _email = value; }
        }
        public string AgencyMemberNumber {
            get { return _agencyMemberNumber; }
            set { _agencyMemberNumber = value; }
        }
        public string BaseSalary {
            get { return _baseSalary; }
            set { _baseSalary = value; }
        }
        public string AgencyFee {
            get { return _agencyFee; }
            set { _agencyFee = value; }
        }
        #endregion


        #region OPTIONAL
        public string Address2 {
            get { return _address2; }
            set { _address2 = value; }
        }
        public string MiddleInitial {
            get { return _middleInitial; }
            set { _middleInitial = value; }
        }
        public string NickName {
            get { return _nickName; }
            set { _nickName = value; }
        }
        public string NationalID {
            get { return _nationalID; }
            set { _nationalID = value; }
        }
        public string LicenseState {
            get { return _licenseState; }
            set { _licenseState = value; }
        }
        public string LicenseNumber {
            get { return _licenseNumber; }
            set { _licenseNumber = value; }
        }
        public string PermanentPhone {
            get { return _permanentPhone; }
            set { _permanentPhone = value; }
        }
        public string SchoolPhone {
            get { return _schoolPhone; }
            set { _schoolPhone = value; }
        }
        public string CellPhone {
            get { return _cellPhone; }
            set { _cellPhone = value; }
        }
        public string WorkPhone {
            get { return _workPhone; }
            set { _workPhone = value; }
        }
        public string OtherPhone {
            get { return _otherPhone; }
            set { _otherPhone = value; }
        }
        public string Email2 {
            get { return _email2; }
            set { _email2 = value; }
        }
        public DateTime HireDate {
            get { return _hireDate; }
            set { _hireDate = value; }
        }
        public string OccupationYearAtSchool {
            get { return _occupationYearAtSchool; }
            set { _occupationYearAtSchool = value; }
        }
        public DateTime EmploymentStartDate {
            get { return _employmentStartDate; }
            set { _employmentStartDate = value; }
        }
        public DateTime EmploymentEndDate {
            get { return _employmentEndDate; }
            set { _employmentEndDate = value; }
        }
        public string School {
            get { return _school; }
            set { _school = value; }
        }
        public string SchoolAddress1 {
            get { return _schoolAddress1; }
            set { _schoolAddress1 = value; }
        }
        public string SchoolAddress2 {
            get { return _schoolAddress2; }
            set { _schoolAddress2 = value; }
        }
        public string SchoolCity {
            get { return _schoolCity; }
            set { _schoolCity = value; }
        }
        public string SchoolState {
            get { return _schoolState; }
            set { _schoolState = value; }
        }
        public string SchoolPostalCode {
            get { return _schoolPostalCode; }
            set { _schoolPostalCode = value; }
        }
        public string SchoolCountry {
            get { return _schoolCountry; }
            set { _schoolCountry = value; }
        }
        public string Major {
            get { return _major; }
            set { _major = value; }
        }
        public string SpringBreak {
            get { return _springBreak; }
            set { _springBreak = value; }
        }
        public string SummerBreak {
            get { return _summerBreak; }
            set { _summerBreak = value; }
        }
        public DateTime GraduationDate {
            get { return _graduationDate; }
            set { _graduationDate = value; }
        }
        public string ExtracurricularActivities {
            get { return _extracurricularActivities; }
            set { _extracurricularActivities = value; }
        }
        public string Career {
            get { return _career; }
            set { _career = value; }
        }
        public MaritalStatus MaritalStatus {
            get { return _maritalStatus; }
            set { _maritalStatus = value; }
        }
        public string SpecialTerms {
            get { return _specialTerms; }
            set { _specialTerms = value; }
        }
        public bool ArrestRecord {
            get { return _arrestRecord; }
            set { _arrestRecord = value; }
        }
        public bool DUIRecord {
            get { return _duiRecord; }
            set { _duiRecord = value; }
        }
        public bool ChildAbuseRecord {
            get { return _childAbuseRecord; }
            set { _childAbuseRecord = value; }
        }
        public bool Smoking {
            get { return _smoking; }
            set { _smoking = value; }
        }
        public bool SmallCraftAbility {
            get { return _smallCraftAbility; }
            set { _smallCraftAbility = value; }
        }
        public DateTime CPRExpiration {
            get { return _cprExpiration; }
            set { _cprExpiration = value; }
        }
        public DateTime FirstAidExpiration {
            get { return _firstAidExpiration; }
            set { _firstAidExpiration = value; }
        }
        public DateTime LifeguardExpiration {
            get { return _lifeguardExpiration; }
            set { _lifeguardExpiration = value; }
        }
        public DateTime WSIExpiration {
            get { return _wsiExpiration; }
            set { _wsiExpiration = value; }
        }
        public string Height {
            get { return _height; }
            set { _height = value; }
        }
        public string Weight {
            get { return _weight; }
            set { _weight = value; }
        }
        public DateTime WildernessEMTExpiration {
            get { return _wildernessEMTExpiration; }
            set { _wildernessEMTExpiration = value; }
        }
        public DateTime RopesExpiration {
            get { return _ropesExpiration; }
            set { _ropesExpiration = value; }
        }
        public DateTime CanoeingExpiration {
            get { return _canoeingExpiration; }
            set { _canoeingExpiration = value; }
        }
        public DateTime SailingExpiration {
            get { return _sailingExpiration; }
            set { _sailingExpiration = value; }
        }
        public string MilitaryExperience {
            get { return _militaryExperience; }
            set { _militaryExperience = value; }
        }
        public string ForeignLanguages {
            get { return _foreignLanguages; }
            set { _foreignLanguages = value; }
        }
        public string MusicalInstruments {
            get { return _musicalInstruments; }
            set { _musicalInstruments = value; }
        }
        #endregion

        #endregion
    }
}