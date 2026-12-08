using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
namespace MilkTeaShop.Controllers {
    public class OrderController : ShopController {
        public ActionResult Invoice(int id) {
            int accountId = (int)Session["AccountId"];
            var order = db.Orders.Include(x=>x.Details).SingleOrDefault(x=>x.Id==id && x.AccountId==accountId);
            if (order == null) return HttpNotFound();
            return View(order);
        }
    }
}
