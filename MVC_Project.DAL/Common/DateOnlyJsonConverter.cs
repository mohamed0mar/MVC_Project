using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Common
{
    internal class DateOnlyJsonConverter: JsonConverter<DateOnly>
    {
        private const string DefaultFormat = "yyyy-dd-MM";

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var s = reader.GetString();
            if (string.IsNullOrWhiteSpace(s))
                throw new JsonException("Expected non-empty date string for DateOnly.");

            // Accept common formats, fallback to DateTime parse if needed
            if (DateOnly.TryParseExact(s, DefaultFormat, null, System.Globalization.DateTimeStyles.None, out var d))
                return d;

            if (DateOnly.TryParse(s, out d))
                return d;

            // try parse as DateTime and convert
            if (DateTime.TryParse(s, out var dt))
                return DateOnly.FromDateTime(dt);

            throw new JsonException($"Unable to parse DateOnly from \"{s}\".");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(DefaultFormat));
        }
    }
}
