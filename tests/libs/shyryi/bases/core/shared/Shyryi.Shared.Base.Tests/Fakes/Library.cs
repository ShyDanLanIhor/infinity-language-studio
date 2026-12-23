using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.Shared.Base.Utils;

namespace Shyryi.Shared.Base.Tests.Fakes;

public class Book :
    IDbEntity
{
    public virtual string Title { get; set; } = null!;
}

public class Shelf :
    IDbEntity
{
    public virtual string Name { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = [];
}

// EF returns subclasses like these when lazy loading is on.
public sealed class BookProxy :
    Book
{
}

public sealed class ShelfProxy :
    Shelf
{
}

public class BookDto
{
    public string Title { get; set; } = null!;
}

public class ShelfDto
{
    public string Name { get; set; } = null!;

    public List<BookDto> Books { get; set; } = [];
}

[AssemblerOf<Book>]
public static class BookAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this BookDto dest, Book src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}

[AssemblerOf<Shelf>]
public static class ShelfAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this ShelfDto dest, Shelf src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}
