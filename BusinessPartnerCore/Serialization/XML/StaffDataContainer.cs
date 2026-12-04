using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    public class StaffDataContainer : IStaffDataContainer {
        #region CONSTANTS
        private const string XML_DOCUMENT_ROOT = "staffDataContainer";
        #endregion

        #region VARIABLES
        private System.Xml.XmlDocument _xmlDocument = null;
        private Versioning.ObjectVersion _returnObjectVersion = Versioning.LatestVersionGet();
        private int _cmClientID;
        private string _token;
        private string _partnerClientID;
        private List<IStaffData> _staffDataList;
        #endregion

        #region CONSTRUCTORS
        public StaffDataContainer() {
        }

        public StaffDataContainer(int cmClientId, string strToken, string partnerClientId, IStaffData[] staffDataArray) {
            this.CMClientID = cmClientId;
            this.Token = strToken;
            this.PartnerClientID = partnerClientId;
            this.StaffDataArray = staffDataArray;
        }

        public StaffDataContainer(int cmClientId, string strToken, string partnerClientId, IStaffData[] staffDataArray, Versioning.ObjectVersion returnObjectVersion) {
            this.CMClientID = cmClientId;
            this.Token = strToken;
            this.PartnerClientID = partnerClientId;
            this.StaffDataArray = staffDataArray;
            this.ReturnObjectVersion = returnObjectVersion;
        }

        public StaffDataContainer(string xmlString) {
            XmlDocument xmlDocument = new XmlDocument();
            try {
                xmlDocument.LoadXml(xmlString);
            } catch (Exception ex) {
                throw new ApplicationException("Parsing of XML failed. Invalid XML document.", ex);
            }
            this.MapToLatestVersion(xmlDocument);
        }

        public StaffDataContainer(XmlDocument xmlDocument) {
            this._xmlDocument = xmlDocument;
            this.MapToLatestVersion(xmlDocument);
        }

        #endregion

        #region UTILITY FUNCTIONS
        /// <summary>
        /// Maps StaffDataContainer XML document to latest version.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        private void MapToLatestVersion(XmlDocument xmlDocument) {
            this._returnObjectVersion = Versioning.ObjectVersion.Undefined;

            // Map to latest version
            if (xmlDocument != null) {
                XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode(string.Concat("/", XML_DOCUMENT_ROOT));
                if (xmlElement.NodeType == XmlNodeType.Element) {
                    string propertyInnerText = string.Empty;

                    if (xmlElement.Attributes[Versioning.VersionKey] != null) {
                        this._returnObjectVersion = (Versioning.ObjectVersion)int.Parse(xmlElement.Attributes[Versioning.VersionKey].Value);
                    }

                    if (this._returnObjectVersion == Versioning.ObjectVersion.Undefined)
                        throw new ApplicationException("Version property not set.");

                    switch (this._returnObjectVersion) {
                        case Versioning.ObjectVersion.v1:
                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "cmClientId");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.CMClientID = int.Parse(propertyInnerText);
                            }

                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "token");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.Token = propertyInnerText;
                            }

                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "partnerClientId");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.PartnerClientID = propertyInnerText;
                            }

                            System.Xml.XmlNode staffDataArrayXmlNode = xmlElement.SelectSingleNode(string.Concat("./", "staffDataArray"));
                            if (staffDataArrayXmlNode != null && staffDataArrayXmlNode.ChildNodes.Count > 0) {
                                List<IStaffData> staffDataList = new List<IStaffData>();
                                foreach (System.Xml.XmlNode staffDataXmlNode in staffDataArrayXmlNode.ChildNodes) {
                                    System.Xml.XmlElement staffDataXmlElement = (System.Xml.XmlElement)staffDataXmlNode;
                                    if (staffDataXmlElement.NodeType == System.Xml.XmlNodeType.Element) {
                                        StaffData staffData = new StaffData(staffDataXmlElement);
                                        staffDataList.Add(staffData);
                                    }
                                }
                                this.StaffDataArray = staffDataList.ToArray();
                            }
                            break;
                        default:
                            break;
                    }

                }
            }
        }
        /// <summary>
        /// Gets the StaffDataContainer property inner text.
        /// </summary>
        /// <param name="parentXmlElement">The parent XML element.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        private string GetPropertyInnerText(System.Xml.XmlElement parentXmlElement, string propertyName) {
            string propertInnerText = string.Empty;
            if (parentXmlElement != null) {
                System.Xml.XmlElement propertyXmlElement = (System.Xml.XmlElement)parentXmlElement.SelectSingleNode(string.Concat("./", propertyName));
                if (propertyXmlElement != null) {
                    propertInnerText = propertyXmlElement.InnerText;
                }
            }
            return propertInnerText;
        }

        public string XmlStringGet() {
            return this.XmlGet().OuterXml;
        }

        public string XmlStringGet(Versioning.ObjectVersion returnObjectVersion) {
            return this.XmlGet(returnObjectVersion).OuterXml;
        }

        public XmlDocument XmlGet() {
            return XmlGet(this.ReturnObjectVersion);
        }

        public XmlDocument XmlGet(Versioning.ObjectVersion returnObjectVersion) {
            System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlRoot = xmlDocument.CreateElement(XML_DOCUMENT_ROOT);
            xmlDocument.AppendChild(xmlRoot);

            XmlAttribute version = xmlDocument.CreateAttribute(Versioning.VersionKey);
            version.Value = ((int)returnObjectVersion).ToString();
            xmlRoot.Attributes.Append(version);

            System.Xml.XmlElement xmlElement = null;

            if (this.CMClientID > 0) {
                xmlElement = xmlDocument.CreateElement("cmClientId");
                xmlElement.InnerText = this.CMClientID.ToString();
                xmlRoot.AppendChild(xmlElement);
            }
            if (!string.IsNullOrEmpty(this.Token)) {
                xmlElement = xmlDocument.CreateElement("token");
                xmlElement.InnerText = this.Token;
                xmlRoot.AppendChild(xmlElement);
            }
            if (!string.IsNullOrEmpty(this.PartnerClientID)) {
                xmlElement = xmlDocument.CreateElement("partnerClientId");
                xmlElement.InnerText = this.PartnerClientID;
                xmlRoot.AppendChild(xmlElement);
            }
            if (this.StaffDataArray.Length > 0) {
                System.Xml.XmlElement staffDataArrayXmlElement = xmlDocument.CreateElement("staffDataArray");
                xmlRoot.AppendChild(staffDataArrayXmlElement);
                foreach (StaffData staffData in this.StaffDataArray) {
                    System.Xml.XmlElement staffDataXmlElement = staffData.XmlGet(xmlDocument);
                    staffDataArrayXmlElement.AppendChild(staffDataXmlElement);
                }
            }
            return xmlDocument;
        }
        #endregion

        #region PROPERTIES
        /// <summary>
        /// Gets or sets the objectVersion.
        /// </summary>
        public Versioning.ObjectVersion ReturnObjectVersion {
            get { return _returnObjectVersion; }
            set { _returnObjectVersion = value; }
        }
        /// <summary>
        /// Gets or sets the CM client ID.
        /// </summary>
        /// <value>The CM client ID.</value>
        public int CMClientID {
            get { return _cmClientID; }
            set { _cmClientID = value; }
        }

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>The token.</value>
        public string Token {
            get { return _token; }
            set { _token = value; }
        }

        /// <summary>
        /// Gets or sets the partner client ID.
        /// </summary>
        /// <value>The partner client ID.</value>
        public string PartnerClientID {
            get { return _partnerClientID; }
            set { _partnerClientID = value; }
        }

        /// <summary>
        /// Gets or sets the staff data array.
        /// </summary>
        /// <value>The staff data array.</value>
        public IStaffData[] StaffDataArray {
            get { return _staffDataList.ToArray(); }
            set { _staffDataList = new List<IStaffData>(value); }
        }
        #endregion
    }
}