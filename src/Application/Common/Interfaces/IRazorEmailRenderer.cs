namespace Application.Common.Interfaces;

public interface IRazorEmailRenderer
{
    Task<string> RenderAsync<T>(string viewPath, T model);
}