using DesignPatterns.FactoryPattern.ViewEngine1;

namespace DesignPatterns.FactoryPattern.ViewEngine2;

public class ViewEngine2Controller : ViewEngine1Controller
{
    protected override IViewEngine CreateViewEngine()
    {
        return new FactoryPattern.ViewEngine2.ViewEngine2();
    }
}