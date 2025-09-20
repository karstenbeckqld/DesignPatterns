namespace DesignPatterns.FactoryPattern;

public interface IViewEngine
{
    String Render(String viewName, Dictionary<String, Object> context);
}