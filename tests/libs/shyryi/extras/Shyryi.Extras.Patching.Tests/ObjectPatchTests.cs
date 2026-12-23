using FluentAssertions;
using Shyryi.Extras.Patching.Impl;
using System.Text.Json;

namespace Shyryi.Extras.Patching.Tests;

public class ObjectPatchTests
{
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web);

    public class PatchedItem
    {
        public string? Name { get; set; }

        public int Count { get; set; }

        public List<string> Tags { get; set; } = new();

        public string Display => $"{Name} ({Count})";
    }

    private static ObjectPatch<PatchedItem> Read(string json) => JsonSerializer.Deserialize<ObjectPatch<PatchedItem>>(json, WebOptions)!;

    [Fact]
    public void FromObject_KeepsOnlyTheNamedProperties()
    {
        var patch = ObjectPatch<PatchedItem>.FromObject(new PatchedItem { Name = "New", Count = 7 }, [nameof(PatchedItem.Name)]);

        patch.GetPatchingPropertyNames().Should().Equal(nameof(PatchedItem.Name));
    }

    [Fact]
    public void FromObject_RejectsUnknownProperties()
    {
        var act = () => ObjectPatch<PatchedItem>.FromObject(new PatchedItem(), ["Missing"]);

        act.Should().Throw<ArgumentException>().WithMessage("*'Missing'*");
    }

    [Fact]
    public void Write_KeepsOnlyThePatchedProperties_InTheNamesOfTheWriter()
    {
        // Written whole, the patch would reset Count and Tags on the receiving side.
        var patch = ObjectPatch<PatchedItem>.FromObject(new PatchedItem { Name = "New", Count = 7 }, [nameof(PatchedItem.Name)]);

        JsonSerializer.Serialize(patch, WebOptions).Should().Be("""{"name":"New"}""");
    }

    [Fact]
    public void ReadAndWrite_KeepTheExplicitNull()
    {
        var patch = Read("""{"name":null}""");

        JsonSerializer.Serialize(patch, WebOptions).Should().Be("""{"name":null}""");
    }

    [Fact]
    public void ApplyTo_ChangesOnlyThePatchedProperties()
    {
        var target = new PatchedItem { Name = "Old", Count = 5, Tags = ["a"] };

        Read("""{"name":"New","tags":["b","c"]}""").ApplyTo(target);

        target.Name.Should().Be("New");
        target.Tags.Should().Equal("b", "c");
        target.Count.Should().Be(5);
    }

    [Fact]
    public void ApplyTo_NullClearsTheProperty()
    {
        var target = new PatchedItem { Name = "Old" };

        Read("""{"name":null}""").ApplyTo(target);

        target.Name.Should().BeNull();
    }

    [Fact]
    public void ApplyTo_SkipsPropertiesWithoutSetter()
    {
        var target = new PatchedItem { Name = "Old" };

        Read("""{"display":"ignored","name":"New"}""").ApplyTo(target);

        target.Name.Should().Be("New");
    }

    [Fact]
    public void TryGetValue_TellsAPresentValueAndAClearedOneFromAnAbsentOne()
    {
        Read("""{"name":"New"}""").TryGetValue(item => item.Name, out var present).Should().BeTrue();
        present.Should().Be("New");

        Read("""{"name":null}""").TryGetValue(item => item.Name, out var cleared).Should().BeTrue();
        cleared.Should().BeNull();

        Read("""{"count":1}""").TryGetValue(item => item.Name, out _).Should().BeFalse();
    }
}
