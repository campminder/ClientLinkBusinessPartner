using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    public class ConnectionRequest : IConnectionRequest {
        #region CONSTANTS
        private const string XML_DOCUMENT_ROOT = "connectionRequest";
        #endregion

        #region VARIABLES
        private Versioning.ObjectVersion _returnObjectVersion = Versioning.LatestVersionGet();
        private int _cmClientID;
        private string _token;
        private string _partnerClientID;
        private int _cmPersonID;
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionRequest"/> class.
        /// </summary>
        public ConnectionRequest() {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionRequest"/> class.
        /// </summary>
        /// <param name="cmClientId">The cm client id.</param>
        /// <param name="cmPersonId">The cm person id.</param>
        /// <param name="strToken">The STR token.</param>
        /// <param name="partnerClientId">The partner client id.</param>
        public ConnectionRequest(int cmClientId, int cmPersonId, string strToken, string partnerClientId) {
            this.CMClientID = cmClientId;
            this.Token = strToken;
            this.PartnerClientID = partnerClientId;
            this.CMPersonID = cmPersonId;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionRequest"/> class.
        /// </summary>
        /// <param name="cmClientId">The cm client id.</param>
        /// <param name="cmPersonId">The cm person id.</param>
        /// <param name="strToken">The STR token.</param>
        /// <param name="partnerClientId">The partner client id.</param>
        /// <param name="returnObjectVersion">The version.</param>
        public ConnectionRequest(int cmClientId, int cmPersonId, string strToken, string partnerClientId, Versioning.ObjectVersion returnObjectVersion) {
            this.CMClientID = cmClientId;
            this.Token = strToken;
            this.PartnerClientID = partnerClientId;
            this.CMPersonID = cmPersonId;
            this.ReturnObjectVersion = returnObjectVersion;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionRequest"/> class.
        /// </summary>
        /// <param name="xmlDocument">The XML document as string.</param>
        public ConnectionRequest(string xmlString) {
            XmlDocument xmlDocument = new XmlDocument();
            try {
                xmlDocument.LoadXml(xmlString);
            } catch (Exception ex) {
                throw new ApplicationException("Parsing of XML failed. Invalid XML document.", ex);
            }
            this.MapToLatestVersion(xmlDocument);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectionRequest"/> class.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        public ConnectionRequest(XmlDocument xmlDocument) {
            this.MapToLatestVersion(xmlDocument);
        }
        #endregion

        #region UTILITY FUNCTIONS
        /// <summary>
        /// Maps ConnectionRequest XML document to latest version.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        private void MapToLatestVersion(XmlDocument xmlDocument) {
            this._returnObjectVersion = Versioning.ObjectVersion.Undefined;

            // Map to latest version
            if (xmlDocument != null) {
                System.Xml.XmlElement xmlElement = (System.Xml.XmlElement)xmlDocument.SelectSingleNode(string.Concat("/", XML_DOCUMENT_ROOT));
                if (xmlElement.NodeType == System.Xml.XmlNodeType.Element) {
                    string propertyInnerText = string.Empty;

                    if (xmlElement.Attributes[Versioning.VersionKey] != null)
                        this._returnObjectVersion = (Versioning.ObjectVersion)int.Parse(xmlElement.Attributes[Versioning.VersionKey].Value);
                    if (this._returnObjectVersion == Versioning.ObjectVersion.Undefined)
                        throw new ApplicationException("Version property not set.");

                    switch (this._returnObjectVersion) {
                        case Versioning.ObjectVersion.v1:
                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "clientID");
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

                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "personID");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.CMPersonID = int.Parse(propertyInnerText);
                            }

                            break;
                        default:
                            break;
                    }

                }
            }
        }
        /// <summary>
        /// Gets the ConnectionRequest property inner text.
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
            XmlDocument xmlDocument = new XmlDocument();
            XmlNode xmlRoot = xmlDocument.CreateElement(XML_DOCUMENT_ROOT);
            xmlDocument.AppendChild(xmlRoot);

            XmlAttribute version = xmlDocument.CreateAttribute(Versioning.VersionKey);
            version.Value = ((int)returnObjectVersion).ToString();
            xmlRoot.Attributes.Append(version);

            System.Xml.XmlElement xmlElement = null;

            switch (returnObjectVersion) {
                case Versioning.ObjectVersion.v1:

                    if (this.CMClientID > 0) {
                        xmlElement = xmlDocument.CreateElement("clientID");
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

                    if (this.CMPersonID > 0) {
                        xmlElement = xmlDocument.CreateElement("personID");
                        xmlElement.InnerText = this.CMPersonID.ToString();
                        xmlRoot.AppendChild(xmlElement);
                    }

                    break;
                default:
                    break;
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
        /// Gets or sets the CM person ID.
        /// </summary>
        /// <value>The CM person ID.</value>
        public int CMPersonID {
            get { return _cmPersonID; }
            set { _cmPersonID = value; }
        }
        #endregion
    }
}