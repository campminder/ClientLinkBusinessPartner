using System;

namespace CMinder.BusinessPartnerCore {
	/// <summary>
	/// The Versioning class Provides standard version numbering.
	/// </summary>
	public class Versioning {
		public const string VersionKey = "version";
		public enum ObjectVersion {
			Undefined = 0,
			v1 = 1
		}
		public static ObjectVersion LatestVersionGet() {
			Array array = Enum.GetValues(typeof(ObjectVersion));
			return (ObjectVersion)(array.Length - 1);
		}
	}
}