using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MilkTeaShop.Models
{
    [Table("Accounts")]
    public class Account {
        public int Id { get; set; }
        [Required, MaxLength(50)] public string Username { get; set; }
        [Required, MaxLength(16)] public byte[] PasswordSalt { get; set; }
        [Required, MaxLength(32)] public byte[] PasswordHash { get; set; }
    }
    [Table("Products")]
    public class Product {
        public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; }
        public decimal Price { get; set; }
        [Required, MaxLength(500)] public string Description { get; set; }
    }
    [Table("Orders")]
    public class Order {
        public Order() { Details = new List<OrderDetail>(); }
        public int Id { get; set; }
        public int AccountId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }
        public virtual ICollection<OrderDetail> Details { get; set; }
    }
    [Table("OrderDetails")]
    public class OrderDetail {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        [Required, MaxLength(100)] public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public virtual Order Order { get; set; }
    }
    public class CartItem {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get { return Price * Quantity; } }
    }
    public class LoginModel {
        [Required(ErrorMessage="Vui lòng nhập tài khoản."), StringLength(50)]
        public string Username { get; set; }
        [Required(ErrorMessage="Vui lòng nhập mật khẩu."), StringLength(128), DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
