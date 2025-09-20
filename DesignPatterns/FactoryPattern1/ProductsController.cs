using DesignPatterns.FactoryPattern.ViewEngine1;
using DesignPatterns.FactoryPattern.ViewEngine2;

namespace DesignPatterns.FactoryPattern;

public class ProductsController :  ViewEngine1Controller
{
    public void ListProducts()
    {
        // Get products from DB

        Dictionary<String, Object> context = new Dictionary<String, Object>();
        // context.Put(products);
        
        Render("products.html", context);
    }
}