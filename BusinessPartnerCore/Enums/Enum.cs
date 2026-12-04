using System;
using System.Reflection;

namespace CMinder.BusinessPartnerCore.Enums.Enum {
    public static class StringEnum {
        public static string GetStringValue(System.Enum value) {
            string output = null;
            Type type = value.GetType();

            System.Reflection.FieldInfo fi = type.GetField(value.ToString());
            Object[] attrs = fi.GetCustomAttributes(typeof(System.Runtime.Serialization.EnumMemberAttribute), false);
            if (attrs != null && attrs.Length > 0) {
                output = ((System.Runtime.Serialization.EnumMemberAttribute)attrs[0]).Value;
            }

            return output;
        }
    }
}