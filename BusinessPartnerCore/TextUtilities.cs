using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CMinder.BusinessPartnerCore {
    //!  The TextUtilities class is responsible for making reusable Text Utilities available. 
    public static class TextUtilities {

		/// <summary>
		/// Returns a string representation of a passed in DateTime object. The return is in a format according to the ISO8601 standard (yyyy-MM-ddTHH:mm:ss.fZ).
		/// </summary>
		/// <param name="dateTime">DateTime object to convert (default is DateTime.Now).</param>
		/// <param name="includeDate">If 'true' then the date portion is included in the return.</param>
		/// <param name="includeTime">If 'true' then the time portion is included in the return.</param>
		/// <param name="precision">If 'true' then milliseconds are included in the return.</param>
		/// <param name="timeZoneOffset">If not null then the timezone portion is included in the return. A value of '0' (zero) represents Zulu (appends 'Z') while a positive/negative number represents the timezone offset.</param>
		/// <returns>ISO8601 standard date and time (yyyy-MM-ddTHH:mm:ss.fZ) as string</returns>
		public static string ISO8601DateStringGet(DateTime? dateTime, bool includeDate, bool includeTime, int precision, decimal? timeZoneOffset) {
			DateTime dt = (dateTime == null) ? DateTime.Now : dateTime.Value;
			StringBuilder sb = new StringBuilder(10);
			if (includeDate)
				sb.Append("yyyy'-'MM'-'dd");
			if (includeTime) {
				if (sb.Length > 0) { sb.Append("'T'"); }
				sb.Append("HH':'mm':'ss");
				if (precision > 0) {
					sb.Append("'.'");
					if (precision > 7) { precision = 7; }
					for (int i = 0; i < precision; i++) {
						sb.Append('f');
					}
				}
				if (timeZoneOffset != null) {
					if (timeZoneOffset.Value == 0) {
						sb.Append("'Z'");
					} else {
						string offset = System.Math.Abs(timeZoneOffset.Value).ToString().Replace('.', ':');
						if (System.Math.Abs(timeZoneOffset.Value) < 10) {
							offset = '0' + offset;
						}
						if (offset.Length == 2) {
							offset += ':';
						}
						offset = offset.PadRight(5, '0');
						sb.Append(timeZoneOffset > 0 ? "'+'" : "'-'");
						sb.Append(offset);
					}
				}
			}
			if (timeZoneOffset != null) {
				return dt.ToUniversalTime().ToString(sb.ToString());
			}
			return dt.ToString(sb.ToString());
		}
	}
}