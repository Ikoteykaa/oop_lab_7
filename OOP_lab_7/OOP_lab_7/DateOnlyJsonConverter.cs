using System;
using System.Globalization;

namespace oop_lab_1
{

    public class DateOnlyJsonConverter : Newtonsoft.Json.JsonConverter<DateOnly>
    {
        private const string Format = "yyyy-MM-dd";

        public override void WriteJson(Newtonsoft.Json.JsonWriter writer, DateOnly value,
                                       Newtonsoft.Json.JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString(Format, CultureInfo.InvariantCulture));
        }

        public override DateOnly ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType,
                                          DateOnly existingValue, bool hasExistingValue,
                                          Newtonsoft.Json.JsonSerializer serializer)
        {

            if (reader.Value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);

            string? text = reader.Value?.ToString();

            if (!DateOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateOnly result))
            {
                throw new Newtonsoft.Json.JsonSerializationException(
                    $"Некоректна дата '{text}'. Очікується формат рррр-мм-дд.");
            }

            return result;
        }
    }
}