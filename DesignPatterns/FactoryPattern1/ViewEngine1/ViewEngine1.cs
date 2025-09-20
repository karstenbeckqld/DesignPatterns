namespace DesignPatterns.FactoryPattern.ViewEngine1;

public class ViewEngine1 : IViewEngine
{
    public String Render(String viewName, Dictionary<String, Object> context)
    {
        return "View rendered by View Engine 1.";
    }
}