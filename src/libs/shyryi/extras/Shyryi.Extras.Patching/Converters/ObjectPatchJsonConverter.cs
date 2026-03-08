using Shyryi.Extras.Patching.Impl;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shyryi.Extras.Patching.Converters;

public class ObjectPatchJsonConverter :
    JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType) return false;

        return typeToConvert.GetGenericTypeDefinition() == typeof(ObjectPatch<>);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var objType = typeToConvert.GetGenericArguments()[0];

        var converterType = typeof(ObjectPatchJsonConverterInner<>).MakeGenericType(objType);

        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private class ObjectPatchJsonConverterInner<TObject> :
        JsonConverter<ObjectPatch<TObject>>
        where TObject : class
    {
        public override ObjectPatch<TObject> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var objectPatch = ObjectPatch<TObject>.From(doc.RootElement, options);

                return objectPatch;
            }
        }

        public override void Write(Utf8JsonWriter writer, ObjectPatch<TObject> patch, JsonSerializerOptions options)
        {
            if (patch is null || !patch.IsSpecified)
            {
                writer.WriteNullValue();
                return;
            }

            var obj = patch.AsObject() as TObject;
            if (obj is null) return;

            var jsonElement = JsonSerializer.SerializeToElement(obj, options);

            var newPatch = ObjectPatch<TObject>.From(jsonElement, options);
            var newPatchRawJson = newPatch.AsRawJsonText();

            using (var doc = JsonDocument.Parse(newPatchRawJson))
            {
                doc.RootElement.WriteTo(writer);
            }
        }
    }
}
