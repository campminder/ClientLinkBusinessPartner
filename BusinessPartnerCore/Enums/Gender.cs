using System;

namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// Provides a mnemonic gender value for the corresponding int value stored in the database
    /// </summary>
    [Serializable()]
    public enum Gender {
        Female = 0,
        Male = 1,
        Coed = 2,
        Undefined = 3
    }
}