using System;
using System.Collections.Generic;
using System.Text;

namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// The Response Object interface
    /// </summary>
    public interface IResponseObject {
        bool Status { get; set; }
        string Details { get; set; }
        string Data { get; set; }
        IErrorObject[] ErrorArray { get; set; }
    }
}