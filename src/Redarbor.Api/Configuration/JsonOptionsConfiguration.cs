namespace Redarbor.Api.Configuration;

public static class JsonOptionsConfiguration
{
    public static void Configure(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = null;
        options.Converters.Add(new FlexibleDateTimeJsonConverterFactory());
    }

    private sealed class FlexibleDateTimeJsonConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert == typeof(DateTime) || typeToConvert == typeof(DateTime?);
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            return typeToConvert == typeof(DateTime)
                ? new FlexibleDateTimeJsonConverter()
                : new NullableFlexibleDateTimeJsonConverter();
        }
    }

    private sealed class FlexibleDateTimeJsonConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return NullableFlexibleDateTimeJsonConverter.Parse(reader)
                ?? throw new JsonException("Expected a date value.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("O", CultureInfo.InvariantCulture));
        }
    }

    private sealed class NullableFlexibleDateTimeJsonConverter : JsonConverter<DateTime?>
    {
        private static readonly string[] AcceptedFormats =
        {
            "yyyy-MM-dd HH:mm:ss",
            "O"
        };

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return Parse(reader);
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStringValue(value.Value.ToString("O", CultureInfo.InvariantCulture));
        }

        public static DateTime? Parse(Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("Expected a date string.");
            }

            var value = reader.GetString();

            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (DateTime.TryParseExact(
                    value,
                    AcceptedFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var exactDate))
            {
                return exactDate;
            }

            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsedDate))
            {
                return parsedDate;
            }

            throw new JsonException($"The value '{value}' is not a supported date format.");
        }
    }
}
