namespace DesignPatterns.FactoryPattern.ViewEngine1;

public class ViewEngine1Controller
{
    public void Render(String viewName, Dictionary<String, Object> context)
    {
        var engine = CreateViewEngine();
        var html = engine.Render(viewName, context);
        Console.WriteLine(html);
    }

    protected virtual IViewEngine CreateViewEngine()
    {
        return new ViewEngine1();
    }
}