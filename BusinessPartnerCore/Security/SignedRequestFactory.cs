using System;
using System.Security.Cryptography;
using System.Text;

namespace CMinder.BusinessPartnerCore
{
    //!  The SignedRequestFactory class is responsible for making message signing encryption and encoding methods shareable. 
    public class SignedRequestFactory
    {

        private string _secret;

        /// <summary>
        /// Initializes a new instance of the <see cref="SignedRequestFactory"/> class.
        /// </summary>
        /// <param name="secret">The secret.</param>
        public SignedRequestFactory(string secret)
        {
            _secret = secret;
        }

        /// <summary>
        /// Determines whether [is valid request] [the specified signed request].
        /// </summary>
        /// <param name="signedRequest">The signed request.</param>
        /// <returns>
        /// 	<c>true</c> if [is valid request] [the specified signed request]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsValidRequest(string signedRequest)
        {
            string[] sigArray = signedRequest.Split('.');

            string encodedSignature = sigArray[0];
            string payload = sigArray[1];

            byte[] payloadBytes = System.Text.Encoding.UTF8.GetBytes(payload);
            byte[] secretBytes = System.Text.Encoding.UTF8.GetBytes(_secret);
            byte[] signedBytes = SignWithHmac(payloadBytes, secretBytes);

            string hmacString = ToUrlBase64String(signedBytes);

            return (hmacString == encodedSignature);
        }

        /// <summary>
        /// Gets the payload.
        /// </summary>
        /// <param name="signedRequest">The signed request.</param>
        /// <returns>Decrypted and unencoded payload.</returns>
        public string GetPayload(string signedRequest)
        {
            if (IsValidRequest(signedRequest))
            {
                string payload = signedRequest.Split('.')[1];
                return System.Text.Encoding.UTF8.GetString(FromBase64ForUrlString(payload));
            }
            else
            {
                throw new System.ApplicationException("Invalid signed request.");
            }
        }

        /// <summary>
        /// Given the payload, gets the signed string.
        /// </summary>
        /// <remarks>Encrypts and 64bit encodes the payload</remarks>
        /// <param name="payload">The payload.</param>
        /// <returns>The encryped/encoded string</returns>
        public string GetSignedString(string payload)
        {

            string urlBase64Payload = ToUrlBase64String(System.Text.Encoding.UTF8.GetBytes(payload));
            byte[] payloadBytes = System.Text.Encoding.UTF8.GetBytes(urlBase64Payload);
            byte[] secretBytes = System.Text.Encoding.UTF8.GetBytes(_secret);
            byte[] signedBytes = SignWithHmac(payloadBytes, secretBytes);

            string hmacString = ToUrlBase64String(signedBytes);

            return string.Concat(hmacString, ".", urlBase64Payload);

        }

        /// <summary>
        /// Convert to the a base64 string.
        /// </summary>
        /// <param name="Input">The input.</param>
        /// <returns></returns>
        private static string ToUrlBase64String(byte[] Input)
        {
            return Convert.ToBase64String(Input).Replace("=", String.Empty)
                                                .Replace('+', '-')
                                                .Replace('/', '_');
        }

        /// <summary>
        /// Signs the with hmac.
        /// </summary>
        /// <param name="dataToSign">The data to sign.</param>
        /// <param name="keyBody">The key body.</param>
        /// <returns>Signed byte array</returns>
        private static byte[] SignWithHmac(byte[] dataToSign, byte[] keyBody)
        {
            using (HMACSHA256 hmacAlgorithm = new HMACSHA256(keyBody))
            {
                hmacAlgorithm.ComputeHash(dataToSign);
                return hmacAlgorithm.Hash;
            }
        }


        /// <summary>
        /// Convert from the base64 for URL string.
        /// </summary>
        /// <param name="base64ForUrlInput">The base64 for URL input.</param>
        /// <returns></returns>
        public static byte[] FromBase64ForUrlString(string base64ForUrlInput)
        {
            int padChars = (base64ForUrlInput.Length % 4) == 0 ? 0 : (4 - (base64ForUrlInput.Length % 4));

            StringBuilder result = new StringBuilder(base64ForUrlInput, base64ForUrlInput.Length + padChars);
            result.Append(String.Empty.PadRight(padChars, '='));

            result.Replace('-', '+');
            result.Replace('_', '/');

            return Convert.FromBase64String(result.ToString());
        }


    }
}