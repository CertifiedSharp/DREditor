//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using UnityEngine;

namespace DREditor.Saving
{
    /// <summary>
    /// JsonConverter that lets JsonUtility deal with Unity specific data types since apparently 
    /// Newtonsoft handles some exposed properties badly. 
    /// </summary>
    public sealed class UnityEngineTypeConverter : JsonConverter
    {
        /// <inheritdoc/>
        /// <remarks>
        /// Sweden Note: From what I've learned from this, in the future if 
        /// there's a unity class that's just data I can probably add it to this list. <br/>
        /// Like animation curves and gradients are just data, 
        /// and classes like that can be specified here.<br/>
        /// Basically if it's a unity native class that's practically a 
        /// struct like Animation Curve and Gradient, 
        /// then it can go here.
        /// </remarks>
        public override bool CanConvert(Type type) =>
            type.Namespace == "UnityEngine" && !type.IsEnum
            && type.Assembly.GetName().Name.StartsWith("UnityEngine")
            && (type.IsValueType || type == typeof(AnimationCurve) || type == typeof(Gradient));

        /// <inheritdoc/>
        public override void WriteJson(JsonWriter writer, object obj, JsonSerializer serializer) =>
            writer.WriteRawValue(JsonUtility.ToJson(obj));

        /// <inheritdoc/>
        public override object ReadJson
            (JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) =>
            reader.TokenType != JsonToken.Null ?
            JsonUtility.FromJson(JToken.Load(reader).ToString(Formatting.None), objectType) :
            objectType.IsValueType ?
            Activator.CreateInstance(objectType) : null;
    }
}
#endif