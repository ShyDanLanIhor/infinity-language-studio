using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.Name;

namespace Shyryi.Infra.Base.EFCore.Tests.Fakes.Entities;

public class TestUser :
    DbIdEntityBase,
    INamed
{
    public string Name { get; set; } = string.Empty;
}
