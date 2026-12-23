using Shyryi.Extras.Patching.Impl;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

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

        // Written through the object with the writer's options, so names and value formats follow the request,
        // but only the patched properties: the others must stay absent, or the receiver would reset them.
        public override void Write(Utf8JsonWriter writer, ObjectPatch<TObject> patch, JsonSerializerOptions options)
        {
            if (patch is null || !patch.IsSpecified)
            {
                writer.WriteNullValue();
                return;
            }

            var values = (TObject)patch.AsObject()!;
            var jsonElement = JsonSerializer.SerializeToElement(values, (JsonTypeInfo<TObject>)options.GetTypeInfo(typeof(TObject)));

            var writtenPatch = ObjectPatch<TObject>.From(jsonElement, options, patch.GetNonPatchingPropertyNames().ToArray());

            writer.WriteRawValue(writtenPatch.AsRawJsonText());
        }
    }
}
