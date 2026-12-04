namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// The Staff Hire Data Container Interface
    /// </summary>
	public interface IStaffDataContainer {
        int CMClientID { get; }
		string Token { get; }
		string PartnerClientID { get; }
        IStaffData[] StaffDataArray { get; }
	}
}