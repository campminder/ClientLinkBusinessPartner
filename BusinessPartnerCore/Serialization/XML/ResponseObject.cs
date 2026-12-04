using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    //!  The ResponseObject class abstracts returning data to CampMinder. 
    public class ResponseObject : IResponseObject {
        #region CONSTANTS
        private const string XML_DOCUMENT_ROOT = "responseObject";
        #endregion

        #region VARIABLES
        private Versioning.ObjectVersion _returnObjectVersion = Versioning.LatestVersionGet();
        private bool _status = false;
        private string _details;
        private string _data;
        private List<IErrorObject> _errorList = new List<IErrorObject>();
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseObject"/> class.
        /// </summary>
        public ResponseObject() {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseObject"/> class.
        /// </summary>
        /// <param name="xmlDocument">The XML document as string.</param>
        public ResponseObject(string xmlString) {
            XmlDocument xmlDocument = new XmlDocument();
            try {
                xmlDocument.LoadXml(xmlString);
            } catch (Exception ex) {
                throw new ApplicationException("Parsing of XML failed. Invalid XML document.", ex);
            }
            this.MapToLatestVersion(xmlDocument);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseObject"/> class.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        public ResponseObject(XmlDocument xmlDocument) {
            this.MapToLatestVersion(xmlDocument);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseObject"/> class.
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="details">The details.</param>
        /// <param name="data">The data.</param>
        public ResponseObject(bool status, string details, string data) {
            this.Status = status;
            this.Details = details;
            this.Data = data;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseObject"/> class.
        /// </summary>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="details">The details.</param>
        /// <param name="data">The data.</param>
        /// <param name="returnObjectVersion">The version.</param>
        public ResponseObject(bool status, string details, string data, Versioning.ObjectVersion returnObjectVersion) {
            this.Status = status;
            this.Details = details;
            this.Data = data;
            this.ReturnObjectVersion = returnObjectVersion;
        }
        #endregion

        #region UTILITY FUNCTIONS
        /// <summary>
        /// Maps Response Object XML document to latest version.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        private void MapToLatestVersion(System.Xml.XmlDocument xmlDocument) {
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
                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "status");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                try { this.Status = bool.Parse(propertyInnerText); } catch { this.Status = false; }
                            }

                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "details");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.Details = propertyInnerText;
                            }

                            propertyInnerText = this.GetPropertyInnerText(xmlElement, "data");
                            if (!string.IsNullOrEmpty(propertyInnerText)) {
                                this.Data = propertyInnerText;
                            }

                            System.Xml.XmlNode errorArrayXmlNode = xmlElement.SelectSingleNode(string.Concat("./", "errorArray"));
                            if (errorArrayXmlNode != null && errorArrayXmlNode.ChildNodes.Count > 0) {
                                List<IErrorObject> errorObjectList = new List<IErrorObject>();
                                foreach (System.Xml.XmlNode errorXmlNode in errorArrayXmlNode.ChildNodes) {
                                    System.Xml.XmlElement errorXmlElement = (System.Xml.XmlElement)errorXmlNode;
                                    if (errorXmlElement.NodeType == System.Xml.XmlNodeType.Element) {
                                        ErrorObject errorObject = new ErrorObject(errorXmlElement);
                                        errorObjectList.Add(errorObject);
                                    }
                                }
                                this.ErrorArray = errorObjectList.ToArray();
                            }
                            break;
                        default:
                            break;
                    }

                }
            }
        }
        /// <summary>
        /// Gets the Response Object property inner text.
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

                    xmlElement = xmlDocument.CreateElement("status");
                    xmlElement.InnerText = this.Status.ToString();
                    xmlRoot.AppendChild(xmlElement);

                    if (!string.IsNullOrEmpty(this.Details)) {
                        xmlElement = xmlDocument.CreateElement("details");
                        xmlElement.InnerText = this.Details;
                        xmlRoot.AppendChild(xmlElement);
                    }

                    if (!string.IsNullOrEmpty(this.Data)) {
                        xmlElement = xmlDocument.CreateElement("data");
                        xmlElement.InnerText = this.Data;
                        xmlRoot.AppendChild(xmlElement);
                    }

                    if (this.ErrorArray.Length > 0) {
                        System.Xml.XmlElement errorArrayXmlElement = xmlDocument.CreateElement("errorArray");
                        xmlRoot.AppendChild(errorArrayXmlElement);
                        foreach (ErrorObject errorObject in this.ErrorArray) {
                            System.Xml.XmlElement errorXmlElement = errorObject.XmlGet(xmlDocument);
                            errorArrayXmlElement.AppendChild(errorXmlElement);
                        }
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
        /// Gets or sets a value indicating whether this <see cref="ResponseObject"/> is status.
        /// </summary>
        /// <value><c>true</c> if status; otherwise, <c>false</c>.</value>
        public bool Status {
            get { return _status; }
            set { _status = value; }
        }

        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>The details.</value>
        public string Details {
            get { return _details; }
            set { _details = value; }
        }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>The data.</value>
        public string Data {
            get { return _data; }
            set { _data = value; }
        }

        /// <summary>
        /// Gets or sets the error array.
        /// </summary>
        /// <value>The error array.</value>
        public IErrorObject[] ErrorArray {
            get { return _errorList.ToArray(); }
            set { _errorList = new List<IErrorObject>(value); }
        }
        #endregion

    }
}