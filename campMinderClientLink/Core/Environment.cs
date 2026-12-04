using System;
using System.Collections.Generic;
using System.Text;

namespace CMinder.CMClientLink
{
    //!  The Environment class is responsible for retrieving application settings from the web.config file. 
    /*!
      The Environment class is a utility class which simplifies using application settings.  For these purposes,
      the app config file is your web.config file.
    */
    public class Environment
    {
        private const string SHARED_KEY = "cm.sharedKey";
        private const string REQ_EXPIRE_MIN  = "cm.signedRequestExpirationMinutes";
        private const string ENDPOINT_URL = "cm.endPointUrl";
        private const string BUS_PARTNER_ID = "cm.businessPartnerId";
        private const string AUTH_REDIR_URL = "cm.authRedirectUrl";

        /// <summary>
        /// Gets the app setting.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public static string GetAppSetting(string key)
        {
            if (System.Configuration.ConfigurationManager.AppSettings[key] != null)
                return System.Configuration.ConfigurationManager.AppSettings[key];
            return string.Empty;
        }

        /// <summary>
        /// Gets the shared key.
        /// </summary>
        /// <value>The shared key.</value>
        public static string SharedKey
        {
            get { 
                string key = GetAppSetting(SHARED_KEY);
                if (key.Equals(string.Empty))
                    throw new ApplicationException(string.Concat("Shared Key (", SHARED_KEY , ") was not specified in app config file."));
                else
                    return key;
            }
        }

        /// <summary>
        /// Gets the endpoint URL.
        /// </summary>
        /// <value>The endpoint URL.</value>
        public static string EndpointUrl
        {
            get { 
                string url = GetAppSetting(ENDPOINT_URL);
                if (url.Equals(string.Empty))
                    throw new ApplicationException(string.Concat("Endpoint URL (", ENDPOINT_URL, ") was not specified in app config file."));
                else
                    return url;
            }
        }

        /// <summary>
        /// Gets the request expiration minutes.
        /// </summary>
        /// <value>The request expiration minutes.</value>
        public static int RequestExpirationMinutes
        {
            get {
                try { return int.Parse(GetAppSetting(REQ_EXPIRE_MIN)); }
                catch { return 2; }
            }
        }

        /// <summary>
        /// Gets the business partner ID.
        /// </summary>
        /// <value>The business partner ID.</value>
        public static int BusinessPartnerID
        {
            get
            {
                try { return int.Parse(GetAppSetting(BUS_PARTNER_ID)); }
                catch { throw new ApplicationException(string.Concat("Business Partner ID (", BUS_PARTNER_ID, ") was not specified in app config file")); }
            }
        }

        /// <summary>
        /// Gets the authorization redirect URL.
        /// </summary>
        /// <value>The authorization redirect URL.</value>
        public static string AuthorizationRedirectUrl
        {
            get
            {
                string url = GetAppSetting(AUTH_REDIR_URL);
                if (url.Equals(string.Empty))
                    throw new ApplicationException(string.Concat("Authorization Redirect URL (", AUTH_REDIR_URL, ") was not specified in app config file."));
                else
                    return url;
                
            }
        }

    }
}
