//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace DREditor
{
    /// <summary>
    /// A Newtonsoft Json Converter to help with the following scenario: <br/>
    /// A field within a class that is serialized and used in save data contains a list of a concrete type 
    /// and must be changed to a serialized reference abstract type or interface. 
    /// <br/><br/>
    /// Example: <br/>
    /// The class BacklogData originally was a list of BacklogLines but then became the abstract type BacklogLineBase. <br/>
    /// In order to apply this change, check this classes code summary section.
    /// </summary>
    /// <typeparam name="T">The new abstract type.</typeparam>
    /// <typeparam name="T2">The old type that will be used as a fallback.</typeparam>
    /// <example>
    /// <code>
    /// // Apply this to the changed property list.
    /// #if NEWTONSOFT_JSON
    /// [JsonProperty("PREVIOUS_FIELD_NAME", ItemConverterType = typeof(BacklogLineConverter))]
    /// #endif
    /// 
    /// // Create a new converter class.
    /// #if NEWTONSOFT_JSON
    /// public class BacklogLineConverter : BackwardsConverter&lt;BacklogLineBase, BacklogLine&gt; { }
    /// #endif
    /// </code>
    /// </example>
    public class BackwardsConverter<T, T2> : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type type) => type == typeof(T);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            JObject obj = JObject.Load(reader);

            Type type = typeof(T2);

            string name = (string)obj["$type"];

            if (name != null)
            {
                var parts = name.Split(',');

                type = serializer.SerializationBinder.BindToType(parts[1].Trim(), parts[0].Trim());
            }

            if (!typeof(T).IsAssignableFrom(type))
                throw new JsonSerializationException($"ALERT: Type: {type} does not inherit {typeof(T).Name}!");

            obj.Remove("$type");

            return obj.ToObject(type, serializer);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) =>
            throw new NotSupportedException();
    }
}
#endif