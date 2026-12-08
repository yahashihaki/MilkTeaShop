using System.Collections.Generic;
using System.Web.Mvc;
using MilkTeaShop.Models;
namespace MilkTeaShop.Controllers {
    // Các trang mua hàng chỉ cho phép truy cập sau khi đăng nhập.
    public abstract class ShopController : Controller {
        protected readonly ShopDbContext db = new ShopDbContext();
        protected override void OnActionExecuting(ActionExecutingContext context) {
            if (Session["AccountId"] == null)
                context.Result = RedirectToAction("Login", "Account");
            base.OnActionExecuting(context);
        }
        protected List<CartItem> Cart {
            get {
                var cart = Session["Cart"] as List<CartItem>;
                if (cart == null) { cart = new List<CartItem>(); Session["Cart"] = cart; }
                return cart;
            }
        }
        protected override void Dispose(bool disposing) {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
