using System;
using System.Web;
using System.Collections.Generic;
using System.Text;
using System.Xml;

using CMinder.BusinessPartnerCore;

namespace CMinder.CMClientLink {
    //!  The Handler class is responsible for listening for and responding to CampMinder requests on behalf of our shared user. 
    //!  IResponseObject StaffHire(string staffDataContainer) which we call in order to retrieve Staff Hire details<br />
    //!  SendPost() which encapsulates posting requests to our CampMinder endpoint.<br />
    public class Handler {
		private HttpContext _context;
		private SignedRequestFactory _signedRequestFactory;

        public const string FN_CLIENT_LINK_CONNECTION = "ClientLinkRequest";
        public const string FN_ESTABLISH_CONNECTION = "EstablishConnection";
        public const string FN_DISCONNECT_CONNECTION = "Disconnect";
		public const string FN_SERVER_TIME_GET = "ServerTimeGet";
        public const string FN_STAFF_HIRE = "StaffHire";

        /// <summary>
        /// Initializes a new instance of the <see cref="Handler"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
		public Handler(HttpContext context) {
			_context = context;

			_signedRequestFactory = new SignedRequestFactory(CMinder.CMClientLink.Environment.SharedKey);

            if (!IsValidSignature) {
                throw new ApplicationException("Invalid GetLinkRequest - signature was invalid!");
            }
		}

		#region Functions
        /// <summary>
        /// Initializes Staff Hires.
        /// </summary>
        /// <param name="staffDataContainer">The staff data container.</param>
        /// <returns></returns>
        public static IResponseObject StaffHire(XmlDocument staffDataContainer) {
            return StaffHire(staffDataContainer.OuterXml);
        }
        /// <summary>
        /// returns the hired Staff.
        /// </summary>
        /// <param name="staffDataContainer">The staff data container.</param>
        /// <param name="dataType">Type of the data.</param>
        /// <returns></returns>
        private static IResponseObject StaffHire(string staffDataContainer) {
            IResponseObject ro = new ResponseObject();
            bool success = true;
            System.Text.StringBuilder reason = new System.Text.StringBuilder();

            try {
                ro = Utility.SendPost(CMinder.CMClientLink.Handler.FN_STAFF_HIRE, staffDataContainer, new SignedRequestFactory(CMinder.CMClientLink.Environment.SharedKey));
                success = ro.Status;
            } catch (Exception ex) {
                success = false;
                reason.Append(ex.Message);
                throw new ApplicationException(string.Concat("Staff Hire post Failed: ", reason.ToString()));
            }

            if (success == false) {
                reason.Append(Utility.GetErrorString(ro.ErrorArray).ToString());
                bool isException = false;
                bool isExceptionOut = false;
                if (bool.TryParse(ro.Details, out isExceptionOut))
                    isException = isExceptionOut;

                if (isException) {
                    throw new ApplicationException(string.Concat("Staff Hire post Failed: ", reason.ToString()));
                }
            }
            return ro;

            //Utility.ConnectionResponse(this._context, success, reason.ToString());
        }
        /// <summary>
        /// Disconnects the specified client ID connection.
        /// </summary>
        /// <param name="clientID">The client ID.</param>
        /// <param name="token">The token.</param>
        /// <param name="partnerClientId">The partner client id.</param>
        /// <returns></returns>
        public static IResponseObject Disconnect(int clientID, string token, string partnerClientId) {
            IResponseObject ro = new ResponseObject();
            bool success = true;
            System.Text.StringBuilder reason = new System.Text.StringBuilder();

            try {
                // JSON Response using CampMinderClientLink dll
                ConnectionRequest cr = new ConnectionRequest(clientID, 0, token, partnerClientId);
                ro = Utility.SendPost(CMinder.CMClientLink.Handler.FN_DISCONNECT_CONNECTION, cr.XmlStringGet(), new SignedRequestFactory(CMinder.CMClientLink.Environment.SharedKey));

                // XML Response
                //XmlDocument xmlDocument = new XmlDocument();
                //ro = Utility.SendPost(CMinder.CMClientLink.Handler.FN_ESTABLISH_CONNECTION, version, BusinessPartnerDataType.XML, xmlDocument.OuterXml, linkRequestHandler.SignedRequestFactory);

                success = ro.Status;

            } catch (Exception ex) {
                success = false;
                reason.Append(ex.Message);
                throw new ApplicationException(string.Concat("Disconnect post Failed: ", reason.ToString()));
            }

            if (success == false) {
                reason.Append(Utility.GetErrorString(ro.ErrorArray).ToString());
                throw new ApplicationException(string.Concat("Disconnect post Failed: ", reason.ToString()));
            }
            return ro;

            //Utility.ConnectionResponse(this._context, success, reason.ToString());
        }
        
		#endregion Functions

		#region Utilities
        /// <summary>
        /// Gets the link request handler.
        /// </summary>
        /// <returns></returns>
		public LinkRequestHandler GetLinkRequestHandler() {
			LinkRequestHandler linkRequestHandler = new LinkRequestHandler(this._context, this._signedRequestFactory);
			if (!linkRequestHandler.IsValidExpirationTime) 
				throw new ApplicationException("Invalid GetLinkRequest - time expired!");
			
			return linkRequestHandler;
		}

        public const string FRM_SIGNED_OBJECT = "signedObject";
        /// <summary>
        /// Gets the signed object.
        /// </summary>
        /// <value>The signed object.</value>
        public string SignedObject {
			get { return this._context.Request.Form[FRM_SIGNED_OBJECT].ToString(); }
		}

        /// <summary>
        /// Gets the SignedRequestFactory
        /// </summary>
        public SignedRequestFactory SignedRequestFactory {
            get { return this._signedRequestFactory; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is valid signature.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is valid signature; otherwise, <c>false</c>.
        /// </value>
        public bool IsValidSignature {
            get {
                try {
                    return // TODO: Validate other post variables
                        (this._signedRequestFactory != null && this._signedRequestFactory.IsValidRequest(SignedObject));
                } catch (Exception ex) {
                    throw new ApplicationException("Invalid GetLinkRequest - signature was invalid!");
                }
			}
		}

		private const string FRM_FN = "fn";
        /// <summary>
        /// Gets the business partner function.
        /// </summary>
        /// <returns></returns>
		public string GetBusinessPartnerFunction() {
			HttpRequest request = _context.Request;
			string fn = String.Empty;
			if (request.Form[FRM_FN] != null)
				fn = request.Form[FRM_FN].ToString();

			return fn;
		}
		#endregion Utilities

        #region Doxygen Main Page
        ///*! \mainpage CampMinder Business Partner ClientLink
        //*
        //* \section overview_sec Overview
        //*
        //* CampMinder provides web-based database management services for summer camps and other entities ("clients").  CampMinder has created an API that allows third-party business partners to interact with clients via our system to facilitate business between you and our clients.  This purpose of this document is to explain to you, the business partner, how to implement our ClientLink API.
        //*
        //* \section generalInfo_sec Client Links - General Information
        //*
        //* ClientLinks must be initiated by Clients.  CampMinder provides a directory of available Business Partners.  For a client to connect his/her system to yours, the client must select your company and complete a CampMinder-provided login form.  
        //*
        //* On the login form, we will display your logo and login instructions.  It is expected that the client will enter his or her username and password credentials to your system on this page.  
        //*
        //* Please note that an important privacy and security feature of CampMinder's ClientLink System is that client login credentials to your system are never transmitted through CampMinder's servers.  Instead, this data is posted directly from a user's browser to your Web Service URL.  We call this POST a "ClientLinkRequest."  
        //*
        //* Once you authenticate the validity of the ClientLinkRequest as well the user's credentials on your system, you will make a behind-the-scenes POST to CampMinder confirming the connection.  CampMinder will mark the ClientLink as "Connected," you will store the necessary data about the link in your system, and you will redirect the HTTP Response to CampMinder's Redirection URL to complete the process.  Should any step in this procedure fail, you will redirect the HTTP Response to CampMinder's Redirection URL with a message indicating the reason for failure.  
        //*
        //* \section technicalDetails_sec Technical Details
        //*  
        //* After a user enters his or her login credentials into the login form we provide and clicks "Connect," we store a record indicating that this user has initiated a "LinkRequest" with your company.  We also generate a secure token that will be used for all communication between CampMinder and your system on behalf of this client.   
        //*
        //* At the same time, we issue from our server a "serverTimeGet" request to your server.  This method returns the current UTC time according to your server in the standard ISO8601 format.  We add a reasonable time lag to this time to establish a request expiration time – a time (on your server) at which the client's login request will no longer be valid.  We sign this derived UTC time with our shared Secret Code so that you can verify that the request (a) came from CampMinder and (b) is an original request.  This signed UTC time is posted to you along with the username and password on the login form.  
        //*
        //* The login is sent as a standard HTTP form POST to your WebService URL.  The following fields are included in this POST:<br />
        //* <ul>
        //* <li>fn: The function being called.  For this request, the function is "clientLinkRequest"</li>
        //* <ul>
        //* <li>Please note: All requests from CampMinder include the field fn.  For instance, the "serverTimeGet" request mentioned above is sent with fn=serverTimeGet.</li>
        //* </ul>
        //* <li>username: The user's username on your system.</li>
        //* <li>password: The user's password on your system.</li>
        //* <li>signedObject (signed): UTC time in ISO8601 format at which this request becomes invalid.  By default, this time is 2 seconds later than the time returned by your server in response to our PING request.</li>
        //* <li>token (signed): The unique token for this client that will be included with all transmissions between our servers on behalf of this client.</li>
        //* <li>clientID: The integer clientID of this client in CampMinder's system.  This integer must be sent with each request on behalf of a client.</li>>
        //* <li>personID: The integer personID of the CampMinder user who initiated the ClientLinkRequest.</li>
        //* </ul>
        //*
        //* Once your HttpHandler identifies the calling function as a "clientLinkRequest," it must verify that the request is valid (ie, the signedObject and token were signed by CampMinder, the expiration date has not passed, and that all fields have been supplied).  
        //*
        //* If any step in this authentication process fails, please follow the instructions below in the section "Responding to the Original Request.".  
        //*
        //* Once you have verified that the request is valid and is from CampMinder, then you may proceed by authenticating within your system the username/password combination submitted by the user.  
        //*
        //* If the username/password combination is valid, you will complete the connection by sending a signed HTTP Request to CampMinder confirming the connection.  This signed HTTP Request has the following parameters:<br />
        //* <ul>
        //* <li>bpid: Your unique businessPartnerId, supplied by CampMinder.</li>
        //* <li>signedJson: A JSON string, signed using our shared Secret Code.  This JSON string represents an EstablishConnectionRequest object and includes the following properties:</li>
        //* <ul>
        //* <li>ClientID: The client's CampMinder ClientID, as an Integer.</li>
        //* <li>PersonID: The CampMinder PersonID, supplied above, who initiated the connection request.</li>
        //* <li>Token: The ClientLink token on behalf of this Client.</li>
        //* <li>PartnerClientID: The client's ClientID in your system, represented as a String.</li>
        //* <li>Function: For this request, the function should be the string "establishConnection"</li>
        //* </ul>
        //* </ul>
        //*
        //* This HTTP Post will receive a signed JSON object as a response, indicating success or failure.
        //*
        //* If CampMinder can verify that this is a valid EstablishConnectionRequest (ie, the request originates from one of your IP addresses and our system has a "LinkRequest" record matching the details above), then CampMinder will change the status of this client's LinkRequest to "Connected," and the channel will be open for future requests from your system.  Otherwise, the status will remain as "LinkRequested" and future requests from your system to CampMinder on behalf of this client will fail entities ("clients").  
        //*
        //* \section responseObject_sec Response Object
        //*  
        //* The JSON object CampMinder returns to you in response to the above post will include the following properties:<br />
        //* <ul>
        //* <li>Success: true/false</li>
        //* <li>Reason: Included only in failed requests and indicates the reason for the failure.</li>
        //* </ul>
        //*  
        //* When you receive a successful response to this post, it is assumed that you will store a record in your system with the following properties:<br />
        //* <ul>
        //* <li>PartnerClientID: Client's unique ID in your system</li>
        //* <li>CampMinderClientID: Client's unique ID in CampMinder.</li>
        //* <li>CampMinderPersonID: CampMinder PersonID of User who initiated request (sent above).</li>
        //* <li>Token: Unique token used for communication on behalf of this client.</li>
        //* <li>ConnectionStatus: Connected or Disconnected (in whatever format is most convenient for you within your system; we recommend an integer enumeration)</li>
        //* </ul>
        //*  
        //* The existence of a record with ConnectionStatus of "Connected" for a Client in your system suggests that the same connection record exists in CampMinder and that there is an open channel for future communication.
        //*  
        //* After a user enters his or her login credentials into the login form we provide and clicks "Connect," we store a record indicating that this user has initiated a "LinkRequest" with your company.  We also generate a secure token that will be used for all communication between CampMinder and your system on behalf of this client.   
        //*
        //* \section respondingOriginalRequest_sec Responding to the Original Request
        //*  
        //* Regardless of whether or not the steps above or successful, you will perform a 304 Response Redirect to the AuthRedirectUrl supplied by CampMinder.  This URL will have a QueryString appended to it with the following parameters:<br />
        //* <ul>
        //* <li>bpid: Your unique businessPartnerID, supplied by CampMinder</li>
        //* <li>success: true/false</li>
        //* <li>reason: (Optional) Reason for false status.</li>
        //* </ul>
        //*/
        #endregion Doxygen Main Page

    }
}