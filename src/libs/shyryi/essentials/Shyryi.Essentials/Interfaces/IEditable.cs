using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Interfaces;

public interface IEditable
{
    EditState EditState { get; set; }
}
