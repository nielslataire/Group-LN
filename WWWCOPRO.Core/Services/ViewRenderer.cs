using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace WWWCOPRO.Services;

/// <summary>Rendert een Razor-view naar een string (voor de e-mails), zoals de oude ViewRenderHelper.</summary>
public class ViewRenderer
{
    private readonly IRazorViewEngine _engine;
    private readonly ITempDataProvider _tempData;
    private readonly IServiceProvider _services;

    public ViewRenderer(IRazorViewEngine engine, ITempDataProvider tempData, IServiceProvider services)
    {
        _engine = engine;
        _tempData = tempData;
        _services = services;
    }

    /// <param name="values">Waarden voor ViewBag/ViewData van de mailweergave.</param>
    public async Task<string> RenderAsync(HttpContext http, string viewPath, object? model = null, IDictionary<string, object?>? values = null)
    {
        var actionContext = new ActionContext(http, http.GetRouteData(), new ActionDescriptor());
        var result = _engine.GetView(null, viewPath, isMainPage: false);
        if (!result.Success) throw new FileNotFoundException("View " + viewPath + " not found.");

        var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary()) { Model = model };
        if (values != null) foreach (var kv in values) viewData[kv.Key] = kv.Value;

        using var sw = new StringWriter();
        var ctx = new ViewContext(actionContext, result.View, viewData, new TempDataDictionary(http, _tempData), sw, new HtmlHelperOptions());
        await result.View.RenderAsync(ctx);
        return sw.ToString();
    }
}
