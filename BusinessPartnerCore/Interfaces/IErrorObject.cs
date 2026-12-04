using System;
using System.Collections.Generic;
using System.Text;

namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// Error Object Interface
    /// </summary>
	public interface IErrorObject {
        string UniqueKey { get; set; }
        string Details { get; set; }
    }
}