using System;
using System.Linq;
using System.Web.Mvc;
using MilkTeaShop.Models;
namespace MilkTeaShop.Controllers {
    public class CartController : ShopController {
        public ActionResult Index() { return View(Cart); }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult QuickAdd(int id)
        {
            var product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            var item = Cart.FirstOrDefault(x => x.ProductId == id);

            if (item == null)
            {
                Cart.Add(new CartItem
                {
                    ProductId = id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });

                TempData["CartMessage"] = "Đã thêm " + product.Name + " vào giỏ hàng.";
            }
            else if (item.Quantity < 99)
            {
                item.Quantity++;
                TempData["CartMessage"] = "Đã tăng số lượng " + product.Name + ".";
            }
            else
            {
                TempData["CartMessage"] = "Số lượng sản phẩm đã đạt giới hạn.";
            }

            return RedirectToAction("Index", "Product");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Add(int id) {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            var item = Cart.FirstOrDefault(x=>x.ProductId == id);
            if (item == null) Cart.Add(new CartItem { ProductId=id, Name=product.Name, Price=product.Price, Quantity=1 });
            else if (item.Quantity < 99) item.Quantity++;
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Remove(int id) {
            Cart.RemoveAll(x=>x.ProductId == id);
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Checkout() {
            if (!Cart.Any()) return RedirectToAction("Index");
            var ids = Cart.Select(x=>x.ProductId).ToList();
            var products = db.Products.Where(x=>ids.Contains(x.Id)).ToDictionary(x=>x.Id);
            if (products.Count != ids.Count) {
                TempData["Error"] = "Có sản phẩm không còn tồn tại. Vui lòng xóa sản phẩm đó khỏi giỏ.";
                return RedirectToAction("Index");
            }
            bool priceChanged = false;
            foreach (var item in Cart) {
                var product = products[item.ProductId];
                if (item.Price != product.Price) priceChanged = true;
                item.Price = product.Price; item.Name = product.Name;
            }
            if (priceChanged) {
                TempData["Error"] = "Giá sản phẩm đã thay đổi. Vui lòng kiểm tra lại trước khi thanh toán.";
                return RedirectToAction("Index");
            }
            var order = new Order { AccountId=(int)Session["AccountId"], CreatedAt=DateTime.Now };
            foreach (var item in Cart) {
                order.Details.Add(new OrderDetail { ProductId=item.ProductId, ProductName=item.Name,
                    UnitPrice=item.Price, Quantity=item.Quantity });
            }
            order.Total = order.Details.Sum(x=>x.UnitPrice*x.Quantity);
            db.Orders.Add(order);
            db.SaveChanges(); // Lưu hóa đơn và chi tiết trong một giao dịch EF.
            Cart.Clear();
            return RedirectToAction("Invoice", "Order", new { id=order.Id });
        }
    }
}
