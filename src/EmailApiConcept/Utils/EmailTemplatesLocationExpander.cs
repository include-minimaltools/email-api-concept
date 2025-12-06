using Microsoft.AspNetCore.Mvc.Razor;

namespace EmailApiConcept.Utils;

public class EmailTemplatesLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context) { }

    public IEnumerable<string> ExpandViewLocations(
        ViewLocationExpanderContext context,
        IEnumerable<string> viewLocations)
    {
        return viewLocations.Concat([
            "/EmailTemplates/Emails/{0}.cshtml",
            "/EmailTemplates/Shared/{0}.cshtml",
            "/EmailTemplates/{1}/{0}.cshtml"
        ]);
    }
}
