using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace CRM.Medical.API.Binding;

internal sealed class UtcDateTimeModelBinderProvider : IModelBinderProvider
{
    private static readonly DateTimeModelBinderProvider Default = new();

    public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
        Default.GetBinder(context) is { } binder ? new UtcDateTimeModelBinder(binder) : null;
}
