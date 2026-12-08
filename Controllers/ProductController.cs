using System.Linq;
using System.Web.Mvc;
namespace MilkTeaShop.Controllers {
    public class ProductController : ShopController {
        public ActionResult Index() { return View(db.Products.OrderBy(x=>x.Id).ToList()); }
        public ActionResult Details(int id) {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }
    }
}
