using CMinder.BusinessPartnerCore.Enums.Enum;
using System.Runtime.Serialization;

namespace CMinder.BusinessPartnerCore {
    public enum StaffHireResultCode {
        [EnumMember(Value = "Undefined")]
        Undefined = 0,
        [EnumMember(Value = "Success")]
        Success = 1,
        [EnumMember(Value = "Duplicate Unique Key in System - Already Hired")]
        FoundDuplicateUniqueKeyHiredRecord = 2,
        [EnumMember(Value = "Duplicate Unique Key in System - Hired to Current Season")]
        FoundDuplicateUniqueKeyNonHiredRecord = 3,
        [EnumMember(Value = "Duplicate Name in System")]
        FoundDuplicateNameRecord = 4,
        [EnumMember(Value = "Duplicate Name in System - Already Hired")]
        FoundDuplicateNameHiredRecord = 5,
        [EnumMember(Value = "Duplicate Name in System - Hired to Current Season")]
        FoundDuplicateNameNonHiredRecord = 6,
        [EnumMember(Value = "Failed: Error Saving Record")]
        ErrorWhileSaving = 7,
        [EnumMember(Value = "Failed: Required Value Missing")]
        ErrorRequiredItemMissing = 8,
        [EnumMember(Value = "Duplicate email address in System")]
        FoundDuplicateEmailAddressRecord = 9,
    }
}