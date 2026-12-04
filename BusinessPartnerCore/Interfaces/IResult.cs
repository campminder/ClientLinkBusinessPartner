namespace CMinder.BusinessPartnerCore {
    public interface IResult {
        StaffHireResultCode ResultCode { get; }
        IErrorObject ErrorObject { get; }
    }
}
