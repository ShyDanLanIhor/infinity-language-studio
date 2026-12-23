using FluentAssertions;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Providers;
using Shyryi.Shared.Base.Tests.Fakes;

namespace Shyryi.Shared.Base.Tests;

public sealed class AssemblerProviderTests
{
    [Fact]
    public void InjectDtoGeneric_EntityItself_CopiesItsValues()
    {
        var dto = new BookDto();

        AssemblerProvider.InjectDtoGeneric(dto, new Book { Title = "Grammar" });

        dto.Title.Should().Be("Grammar");
    }

    [Fact]
    public void InjectDtoGeneric_SubclassOfTheEntity_CopiesItsValues()
    {
        var dto = new BookDto();
        Book book = new BookProxy { Title = "Grammar" };

        AssemblerProvider.InjectDtoGeneric(dto, book);

        dto.Title.Should().Be("Grammar");
    }

    [Fact]
    public void InjectDtoGeneric_ListOfSubclasses_CopiesEveryItem()
    {
        var dto = new ShelfDto();
        Shelf shelf = new ShelfProxy { Name = "English", Books = [new BookProxy { Title = "Grammar" }, new BookProxy { Title = "Reader" }] };

        AssemblerProvider.InjectDtoGeneric(dto, shelf);

        dto.Name.Should().Be("English");
        dto.Books.Select(book => book.Title).Should().Equal("Grammar", "Reader");
    }

    [Fact]
    public void GetDtoInjectionMethodFor_DtoTheMethodDoesNotTake_FindsNothing()
    {
        var assembler = AssemblerProvider.GetAssemblerByEntityType(typeof(Book))!.Value;

        assembler.GetDtoInjectionMethodFor(typeof(BookDto), typeof(Book)).Should().ContainSingle();
        assembler.GetDtoInjectionMethodFor(typeof(IdInfo<Guid>), typeof(Book)).Should().BeEmpty();
    }

    [Fact]
    public void Invoke_ValuesTheMethodDoesNotTake_ThrowsToTheCaller()
    {
        var method = AssemblerProvider.GetAssemblerByEntityType(typeof(Book))!.Value.GetDtoInjectionMethodFor(typeof(BookDto), typeof(Book)).Single();

        // Thrown where nobody can catch it, the exception used to end the whole process.
        var invoke = () => method.Invoke(new ShelfDto(), new Shelf());

        invoke.Should().Throw<InvalidOperationException>();
    }
}
