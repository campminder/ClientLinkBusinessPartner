using System;
using System.Web;
using System.Collections.Generic;
using System.Text;
using System.Xml;

using CMinder.BusinessPartnerCore;

namespace CMinder.CMClientLink {
    //!  The Utility class is responsible for exposing reusable utility methods commonly used throughout the project.  Of some interest are:<br />
    //!  ServerGetTime() which we call in order to determine server time differences<br />
    //!  GetErrorString() which will return the reasons a request may have failed (for instance no credential match).<br />
    //!  SendPost() which encapsulates posting requests to our CampMinder endpoint.<br />
    public static class Utility {


        #region Business Partner Functions

        /// <summary>
        /// Get the Servers time.
        /// </summary>
        /// <returns></returns>
        public static ResponseObject ServerTimeGet() {
            ResponseObject ro = new ResponseObject(true, "serverTimeGet", TextUtilities.ISO8601DateStringGet(DateTime.Now.ToUniversalTime(), true, true, 0, 0M));
            return ro;
        }

        /// <summary>
        /// Get the Response.
        /// </summary>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="details">The details.</param>
        /// <param name="xmlDoc">The XML doc.</param>
        /// <returns></returns>
        public static ResponseObject ResponseGet(bool status, string details, XmlDocument xmlDoc) {
            ResponseObject ro = new ResponseObject(status, details, xmlDoc.OuterXml);
            return ro;
        }

        /// <summary>
        /// Get the Response.
        /// </summary>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="details">The details.</param>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        public static ResponseObject ResponseGet(bool status, string details, string data) {
            ResponseObject ro = new ResponseObject(status, details, data);
            return ro;
        }

        /// <summary>
        /// Get the Connection's response.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="success">if set to <c>true</c> [success].</param>
        /// <param name="reason">The reason.</param>
        public static void ConnectionResponse(HttpContext context, bool success, string reason) {
            HttpResponse response = context.Response;
            HttpServerUtility server = context.Server;
            response.Redirect(string.Concat(CMinder.CMClientLink.Environment.AuthorizationRedirectUrl, "?success=", success.ToString(), "&bpid=", CMinder.CMClientLink.Environment.BusinessPartnerID.ToString(), "&reason=", server.UrlEncode(reason)), true);
        }

        /// <summary>
        /// Gets the error string.
        /// </summary>
        /// <param name="errorArray">The error array.</param>
        /// <returns></returns>
        public static StringBuilder GetErrorString(IErrorObject[] errorArray) {
            StringBuilder reason = new StringBuilder();

            foreach (IErrorObject error in errorArray) {
                if (!string.IsNullOrEmpty(error.UniqueKey)) {
                    reason.Append(error.UniqueKey);
                    reason.Append(": ");
                }
                reason.Append(error.Details);
                reason.Append(";");
            }

            return reason;
        }

        /// <summary>
        /// Sends the post.
        /// </summary>
        /// <param name="function">The function.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="data">The data.</param>
        /// <param name="signedRequestFactory">The signed request factory.</param>
        /// <returns></returns>
        public static ResponseObject SendPost(string function, string data, SignedRequestFactory signedRequestFactory) {
            ResponseObject ro = new ResponseObject();

            string signedString = signedRequestFactory.GetSignedString(data);
            string postData = string.Concat("businessPartnerID=", Environment.BusinessPartnerID.ToString(),
                "&fn=", function,
                "&signedObject=", signedString);
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            byte[] byteData = encoding.GetBytes(postData);


            System.Net.WebRequest request = System.Net.WebRequest.Create(Environment.EndpointUrl);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = byteData.Length;
            System.IO.Stream requestStream = request.GetRequestStream();
            requestStream.Write(byteData, 0, byteData.Length);
            requestStream.Close();

            System.Net.HttpWebResponse response = (System.Net.HttpWebResponse)request.GetResponse();

            string responseStatus = response.StatusDescription;

            if (!responseStatus.ToLower().Equals("ok")) {

            } else {
                System.IO.Stream s = response.GetResponseStream();
                System.IO.StreamReader sr = new System.IO.StreamReader(s);

                string strResponse = sr.ReadToEnd();
                if (!String.IsNullOrWhiteSpace(strResponse)) {
                    ro = new ResponseObject(strResponse);
                }
            }

            return ro;
        }

        #endregion Business Partner Functions

    }
}
