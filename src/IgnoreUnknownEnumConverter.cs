using Newtonsoft.Json;
using System;

namespace QM_ContextMenuHotkeys
{
    /// <summary>
    /// Serializes enums as strings, while ignoring names that are not present in the enum.
    /// If the value is a string and it is not in the Enum type specified, it will return int.MinValue.
    /// </summary>
    public sealed class IgnoreUnknownEnumConverter : JsonConverter
    {

        public override bool CanConvert(Type objectType)
        {
            
            return objectType.IsEnum;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return existingValue ?? Activator.CreateInstance(objectType);
            }

            string value = reader.Value?.ToString();
            if (value == null)
            {
                return existingValue ?? Activator.CreateInstance(objectType);
            }

            bool parseSuccess = Enum.TryParse(objectType, value, true, out object enumValue);

            if (IsNumeric(value) 
                || (parseSuccess && Enum.IsDefined(objectType, enumValue))
                || objectType.IsDefined(typeof(FlagsAttribute), false))
            {
                return enumValue;
            }

            // If the value is not numeric, not defined in the enum, and the enum is not a Flags enum, return int.MinValue.
            return int.MinValue;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString());
        }

        private static bool IsNumeric(string value)
        {
            return int.TryParse(value, out _);
        }
    }
}
