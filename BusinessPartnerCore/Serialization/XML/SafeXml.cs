using System;
using System.IO;
using System.Xml;

namespace CMinder.BusinessPartnerCore {
    //!  The SafeXml class parses untrusted XML without DTDs or external entities.
    /*!
      Use SafeXml.Load instead of XmlDocument.LoadXml for any XML that comes from outside this process
      (signed payloads, HTTP responses). It blocks XXE (XML External Entity) attacks, which can read local
      files or make the server call other URLs, and entity-expansion attacks ("billion laughs").
    */
    public static class SafeXml {

        /// <summary>
        /// Parses an XML string into an XmlDocument with DTD processing prohibited and no external resolver.
        /// </summary>
        /// <param name="xmlString">The XML to parse.</param>
        /// <returns>The parsed document.</returns>
        /// <exception cref="XmlException">The XML is malformed or contains a DTD.</exception>
        public static XmlDocument Load(string xmlString) {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;
            settings.XmlResolver = null;

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;

            using (StringReader stringReader = new StringReader(xmlString))
            using (XmlReader xmlReader = XmlReader.Create(stringReader, settings)) {
                xmlDocument.Load(xmlReader);
            }
            return xmlDocument;
        }
    }
}
