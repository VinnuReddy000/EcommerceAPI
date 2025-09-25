using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using WebApplication1.Controllers;

namespace WebApplication1.Models
{
    public class user
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }

    }
    public class EmployeeModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class CountryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class ProductModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public decimal discountPercentage { get; set; }
        public decimal rating { get; set; }
        public int stock { get; set; }
        public string brand { get; set; }
        public string category { get; set; }
        public string thumbnail { get; set; }
    }
    public class CartModel
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public int? Quantity { get; set; }
        public decimal? TotalPrice { get; set; }
        public int? UserId { get; set; }
    }
    public class UserModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password_hash { get; set; }
        public DateTime created_on { get; set; }
        public DateTime updated_on { get; set; }
        public int role_id { get; set; }
    }
    public class LoginDto
    {
        [Key] public string email { get; set; }
        public string password { get; set; }
    }
    public class BillingDetails
    {
        [Key] public int? billing_id { get; set;}
        public int? user_id { get; set;}
        public string? full_name { get; set;}
        public string? email { get; set;}
        public string? phone_number { get; set;}
        public string? address_line1 { get; set;}
        public string? address_line2 { get; set;}
        public string? city {get; set;}
        public string? state { get; set;}
        public string? zip_code { get; set;}
        public string? country { get; set;}
        public string? payment_method { get; set;}
        public string? card_number { get; set;}
        public int? card_expiry_month { get; set;}
        public int? card_expiry_year { get; set;}
        public string? card_cvc { get; set;}
        public decimal? billing_amount { get; set;}
        public string? currency { get; set;}
        public string? payment_status { get; set;}
        public string? transaction_id { get; set;}
        public DateTime? billing_date {  get; set;}
        public string? additional_notes { get; set;}
    }
}
