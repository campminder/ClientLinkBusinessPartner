<%@ WebHandler Language="C#" Class="Handler" %>

using System;
using System.Xml;
using System.Web;
using CMinder.CMClientLink;
using CMinder.BusinessPartnerCore;

//!  The Handler class (ashx) is responsible for listening for and responding to CampMinder requests on behalf of our shared user (see CMinder.CMClientLink.Handler)
public class Handler : IHttpHandler {
    private HttpContext _context;
    CMinder.CMClientLink.Handler _handler;

    /// <summary>
    /// Processes the request.
    /// </summary>
    /// <param name="context">The context.</param>
    public void ProcessRequest(HttpContext context) {
        this._context = context;

        HttpResponse response = _context.Response;

        try {
            this._handler = new CMinder.CMClientLink.Handler(this._context);
        } catch (Exception ex) {
            this.ConnectionFailed(ex.Message);
        }

        string businessPartnerFunction = this._handler.GetBusinessPartnerFunction();

        ResponseObject ro = null;
        switch (businessPartnerFunction) {
            case CMinder.CMClientLink.Handler.FN_CLIENT_LINK_CONNECTION:
                LinkRequestHandler linkRequestHandler = null;
                try {
                    linkRequestHandler = this._handler.GetLinkRequestHandler();
                } catch (Exception ex) {
                    this.ConnectionFailed(ex.Message);
                }
                if (linkRequestHandler != null) {
                    this.ClientLinkRequest(linkRequestHandler);
                }
                break;

            case CMinder.CMClientLink.Handler.FN_DISCONNECT_CONNECTION:
                // Record disconnect
                //  Reply with success/failure

                string xmlString = this._handler.SignedRequestFactory.GetPayload(this._handler.SignedObject);
                ConnectionRequest cr = new ConnectionRequest(xmlString);

                string partnerClientID = cr.PartnerClientID;
                
                ro = Utility.ResponseGet(true, CMinder.CMClientLink.Handler.FN_DISCONNECT_CONNECTION, new XmlDocument());
                //ro = Utility.ResponseGet(true, CMinder.CMClientLink.Handler.FN_DISCONNECT_CONNECTION, "Businss Partner disconnected okay.");
                response.Write(ro.XmlStringGet());
                break;
            case CMinder.CMClientLink.Handler.FN_SERVER_TIME_GET:
                ro = Utility.ServerTimeGet();
                response.Write(ro.XmlStringGet());
                break;
            default:
                this.ConnectionFailed("No matching function");
                break;
        }
    }

    /// <summary>
    /// Report a connection failed.
    /// </summary>
    /// <param name="reason">The reason.</param>
    private void ConnectionFailed(string reason) {
        Utility.ConnectionResponse(this._context, false, reason);
    }

    /// <summary>
    /// Initialize a Client link request.
    /// </summary>
    /// <param name="linkRequestHandler">The link request handler.</param>
    private void ClientLinkRequest(LinkRequestHandler linkRequestHandler) {
        HttpContext context = _context;
        bool authenticationSuccess = true;

        if (!authenticationSuccess) {
            this.ConnectionFailed("Login failed");
        } else {
            // store linkRequested record on local system
            string partnerClientId = "abcde";

            ResponseObject ro = new ResponseObject();
            bool success = true;
            System.Text.StringBuilder reason = new System.Text.StringBuilder();
            try {
                ConnectionRequest cr = linkRequestHandler.GetConnectionRequest(partnerClientId);
                ro = Utility.SendPost(CMinder.CMClientLink.Handler.FN_ESTABLISH_CONNECTION, cr.XmlStringGet(), linkRequestHandler.SignedRequestFactory);

                success = ro.Status;
                if (success == false) {
                    reason.Append(Utility.GetErrorString(ro.ErrorArray).ToString());
                }

            } catch (Exception ex) {
                success = false;
                reason.Append(ex.Message);
            }

            Utility.ConnectionResponse(this._context, success, reason.ToString());

        }
    }

    /// <summary>
    /// Gets a value indicating whether this instance is reusable.
    /// </summary>
    /// <value>
    /// 	<c>true</c> if this instance is reusable; otherwise, <c>false</c>.
    /// </value>
    public bool IsReusable {
        get {
            return false;
        }
    }
}