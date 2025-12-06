using Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace Infrastructure.Services;

public class RazorEmailRenderer(
    IRazorViewEngine viewEngine,
    IServiceProvider serviceProvider,
    ITempDataProvider tempDataProvider) : IRazorEmailRenderer
{
    private readonly IRazorViewEngine _viewEngine = viewEngine;
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private readonly ITempDataProvider _tempDataProvider = tempDataProvider;

    public async Task<string> RenderAsync<T>(string viewPath, T model)
    {
        var httpContext = new DefaultHttpContext
        {
            RequestServices = _serviceProvider
        };

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor()
        );

        var viewResult = _viewEngine.GetView(null, viewPath, false);

        if (!viewResult.Success)
            throw new FileNotFoundException($"Razor view not found: {viewPath}");

        using var sw = new StringWriter();

        var viewDictionary =
            new ViewDataDictionary<T>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

        var viewContext = new ViewContext(
            actionContext,
            viewResult.View,
            viewDictionary,
            new TempDataDictionary(httpContext, _tempDataProvider),
            sw,
            new HtmlHelperOptions()
        );

        await viewResult.View.RenderAsync(viewContext);

        return sw.ToString();
    }
}
