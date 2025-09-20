namespace DesignPatterns.FactoryPattern.ViewEngine2;

public class ViewEngine2 : IViewEngine
{
    public String Render(String viewName, Dictionary<String, Object> context)
    {
        return "View rendered by View Engine 2.";
    }
}