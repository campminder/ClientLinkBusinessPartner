using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    public class ErrorObject : IErrorObject {
        #region CONSTANTS
        private const string XML_ELEMENT_NAME = "errorObject";
        #endregion

        #region VARIABLES
        private System.Xml.XmlElement _xmlElement = null;
        private Versioning.ObjectVersion _returnObjectVersion = Versioning.LatestVersionGet();
        private string _uniqueKey;
        private string _details;
        #endregion

        #region CONSTRUCTORS
        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorObject"/> class.
        /// </summary>
        public ErrorObject() {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorObject"/> class.
        /// </summary>
        /// <param name="xmlElement">The XML element.</param>
        public ErrorObject(XmlElement xmlElement) {
            this._xmlElement = xmlElement;
            MapToLatestVersion(xmlElement);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorObject"/> class.
        /// </summary>
        /// <param name="uniqueKey">The unique key.</param>
        /// <param name="details">The details.</param>
        public ErrorObject(string uniqueKey, string details) {
            this.UniqueKey = uniqueKey;
            this.Details = details;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorObject"/> class.
        /// </summary>
        /// <param name="uniqueKey">The unique key.</param>
        /// <param name="details">The details.</param>
        /// <param name="returnObjectVersion">The version.</param>
        public ErrorObject(string uniqueKey, string details, Versioning.ObjectVersion returnObjectVersion) {
            this.UniqueKey = uniqueKey;
            this.Details = details;
            this.ReturnObjectVersion = returnObjectVersion;
        }
        #endregion

        #region UTILITY FUNCTIONS
        /// <summary>
        /// Maps Error Object XML document to latest version.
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
                        propertyInnerText = this.GetPropertyInnerText("uniqueKey");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.UniqueKey = propertyInnerText;
                        }

                        propertyInnerText = this.GetPropertyInnerText("details");
                        if (!string.IsNullOrEmpty(propertyInnerText)) {
                            this.Details = propertyInnerText;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        /// <summary>
        /// Gets the Error Object property inner text.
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
        public string XmlStringGet(XmlDocument xmlDocument) {
            return this.XmlGet(xmlDocument).OuterXml;
        }
        public string XmlStringGet(XmlDocument xmlDocument, Versioning.ObjectVersion returnObjectVersion) {
            return this.XmlGet(xmlDocument, returnObjectVersion).OuterXml;
        }
        public XmlElement XmlGet(XmlDocument xmlDocument) {
            return XmlGet(xmlDocument, this.ReturnObjectVersion);
        }
        public XmlElement XmlGet(XmlDocument xmlDocument, Versioning.ObjectVersion returnObjectVersion) {
            XmlElement xmlElement = xmlDocument.CreateElement(XML_ELEMENT_NAME);

            XmlAttribute version = xmlDocument.CreateAttribute(Versioning.VersionKey);
            version.Value = ((int)returnObjectVersion).ToString();
            xmlElement.Attributes.Append(version);

            XmlElement xmlPropertyElement = null;

            switch (returnObjectVersion) {
                case Versioning.ObjectVersion.v1:

                    if (!string.IsNullOrEmpty(this.UniqueKey)) {
                        xmlPropertyElement = xmlDocument.CreateElement("uniqueKey");
                        xmlPropertyElement.InnerText = this.UniqueKey;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    if (!string.IsNullOrEmpty(this.Details)) {
                        xmlPropertyElement = xmlDocument.CreateElement("details");
                        xmlPropertyElement.InnerText = this.Details;
                        xmlElement.AppendChild(xmlPropertyElement);
                    }

                    break;
                default:
                    break;
            }
            return xmlElement;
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
        /// Gets or sets the unique key.
        /// </summary>
        /// <value>The unique key.</value>
        public string UniqueKey {
            get { return _uniqueKey; }
            set { _uniqueKey = value; }
        }
        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>The details.</value>
        public string Details {
            get { return _details; }
            set { _details = value; }
        }
        #endregion
    }
}