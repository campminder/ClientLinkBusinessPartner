using System;
using CMinder.BusinessPartnerCore;

namespace CMinder.CMClientLink {
    //!  The LinkRequestHandler class is responsible for handling Client Connection Requests. 
    /*!
     * You are being supplied the client's Username and Password in your Domain.  You will want to
     * authenticate the user and provide reasons why a request may have failed (no match, subscription
     * expired, service is down, etc).
    */
    public class LinkRequestHandler {
		System.Web.HttpContext _context;
		System.Web.HttpRequest _request;
		System.Web.HttpResponse _response;
		System.Web.HttpServerUtility _server;
		SignedRequestFactory _signedRequestFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkRequestHandler"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="signedRequestFactory">The signed request factory.</param>
        public LinkRequestHandler(System.Web.HttpContext context, SignedRequestFactory signedRequestFactory) {
			_context = context;
			_request = context.Request;
			_response = context.Response;
			_server = context.Server;
            _signedRequestFactory = signedRequestFactory;
		}

        /// <summary>
        /// Gets the signed request factory.
        /// </summary>
        /// <value>The signed request factory.</value>
        public SignedRequestFactory SignedRequestFactory {
            get { return _signedRequestFactory; }
        }
        
        private const string FRM_TOKEN = "token";
        /// <summary>
        /// Gets the token.
        /// </summary>
        /// <value>The token.</value>
		public string Token {
			get { return _request.Form[FRM_TOKEN].ToString(); }
		}

		private const string FRM_USERNAME = "username";
        /// <summary>
        /// Gets the username.
        /// </summary>
        /// <value>The username.</value>
		public string Username {
			get { return _request.Form[FRM_USERNAME].ToString(); }
		}

		private const string FRM_PASSWORD = "password";
        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <value>The password.</value>
		public string Password {
			get { return _request.Form[FRM_PASSWORD].ToString(); }
		}

		private const string FRM_CLIENT_ID = "clientID";
        /// <summary>
        /// Gets the client ID.
        /// </summary>
        /// <value>The client ID.</value>
		public int ClientID {
			get { return int.Parse(_request.Form[FRM_CLIENT_ID].ToString()); }
		}

		private const string FRM_PERSON_ID = "personID";
        /// <summary>
        /// Gets the user ID.
        /// </summary>
        /// <value>The user ID.</value>
        public int PersonID {
            get { return int.Parse(_request.Form[FRM_PERSON_ID].ToString()); }
		}

        private const string FRM_SIGNED_OBJECT = "signedObject";
        /// <summary>
        /// Gets the signed object.
        /// </summary>
        /// <value>The signed object.</value>
        public string SignedObject {
            get { return _request.Form[FRM_SIGNED_OBJECT].ToString(); }
        }

        /// <summary>
        /// Gets the IP address.
        /// </summary>
        /// <value>The IP address.</value>
        public string IPAddress {
			get { return _request.UserHostAddress; }
		}

        /// <summary>
        /// Gets the expiration time.
        /// </summary>
        /// <value>The expiration time.</value>
		public DateTime ExpirationTime {
			get {
                return DateTime.Parse(_signedRequestFactory.GetPayload(SignedObject));
			}
		}

        /// <summary>
        /// Gets a value indicating whether this instance is valid expiration time.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is valid expiration time; otherwise, <c>false</c>.
        /// </value>
        public bool IsValidExpirationTime {
            get {
                return
                    (DateTime.Now < ExpirationTime);
            }
        }

        /// <summary>
        /// Gets the connection request.
        /// </summary>
        /// <param name="partnerClientId">The partner client id.</param>
        /// <returns></returns>
        public ConnectionRequest GetConnectionRequest(string partnerClientId) {
            return new ConnectionRequest(ClientID, PersonID, Token, partnerClientId);
        }

	}
}