namespace CMinder.BusinessPartnerCore {
    /// <summary>
    /// The Connection Request interface
    /// </summary>
	public interface IConnectionRequest {
		int CMClientID { get; }
		string Token { get; }
		string PartnerClientID { get; }
		int CMPersonID { get; }
	}
}