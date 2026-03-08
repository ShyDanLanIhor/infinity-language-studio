using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.WebApi.Base.AspNetCore.Attributes;

namespace Shyryi.WebApi.Base.AspNetCore.Conventions;

public class ControllerNameConvention :
    IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var controllerNameAttr = controller.Attributes.OfType<ControllerNameAttribute>()
                                                      .FirstOrDefault();
        if (controllerNameAttr is null) return;
        if (controllerNameAttr.Name.IsNullOrWhiteSpace()) return;

        controller.ControllerName = controllerNameAttr.Name;
    }
}
