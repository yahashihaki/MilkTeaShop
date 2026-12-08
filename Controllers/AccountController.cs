using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;
using MilkTeaShop.Models;
namespace MilkTeaShop.Controllers {
    public class AccountController : Controller {
        [HttpGet] public ActionResult Login() {
            if (Session["AccountId"] != null) return RedirectToAction("Index", "Product");
            return View(new LoginModel());
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model) {
            if (!ModelState.IsValid) return View(model);
            using (var db = new ShopDbContext()) {
                var account = db.Accounts.SingleOrDefault(x => x.Username == model.Username);
                if (account == null || !Verify(model.Password, account)) {
                    ModelState.AddModelError("", "Tài khoản hoặc mật khẩu không đúng.");
                    return View(model);
                }
                Session.Clear();
                Session["AccountId"] = account.Id;
                Session["Username"] = account.Username;
            }
            return RedirectToAction("Index", "Product");
        }
        private static bool Verify(string password, Account account) {
            using (var kdf = new Rfc2898DeriveBytes(password, account.PasswordSalt, 600000, HashAlgorithmName.SHA256)) {
                byte[] hash = kdf.GetBytes(32);
                if (account.PasswordHash.Length != hash.Length) return false;
                int diff = 0;
                for (int i=0; i<hash.Length; i++) diff |= hash[i] ^ account.PasswordHash[i];
                return diff == 0;
            }
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Logout() {
            Session.Clear(); Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
