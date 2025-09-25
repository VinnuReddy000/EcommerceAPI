using Azure.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Org.BouncyCastle.Crypto.Generators;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {

        private readonly EmployeeDbContext _employeeDbContext;

        public EmployeeController(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }

        [HttpGet]
        [Route("EmployeeList")]
        public IEnumerable<dynamic> GetAllEmployees()
        {
            return _employeeDbContext.Employees.ToList();
        }
        [HttpPost]
        [Route("CreateEmployee")]
        public IEnumerable<dynamic> CreateEmployee(EmployeeModel emp)
        {
            var employeeWithHighestId = _employeeDbContext.Employees.OrderByDescending(e => e.Id).FirstOrDefault();
            var addedEntity = _employeeDbContext.Employees.Add(emp);
            emp.Id = employeeWithHighestId.Id + 1;
            _employeeDbContext.SaveChanges();
            return new List<dynamic> { addedEntity.Entity };
        }

        [HttpPost]
        [Route("EmployeeSearch")]
        public IEnumerable<EmployeeModel> GetEmployeeSearch(EmployeeModel empdata)
        {
            var query = _employeeDbContext.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(empdata.Name))
            {
                query = query.Where(emp => emp.Name.Contains(empdata.Name));
            }

            if (!string.IsNullOrEmpty(empdata.Email))
            {
                query = query.Where(emp => emp.Email.Contains(empdata.Email));
            }
            return query.ToList();
        }

        [HttpDelete]
        [Route("DeleteEmployee")]
        public IActionResult DeleteEmployee(int id)
        {
            var Data = _employeeDbContext.Employees.FirstOrDefault(n => n.Id == id);
            if (Data == null)
            {
                return NotFound();
            }
            _employeeDbContext.Employees.Remove(Data);
            _employeeDbContext.SaveChanges();
            return Ok(Data);
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class Country : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public Country(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }
        [HttpGet]
        [Route("CountryList")]
        public IEnumerable<dynamic> GetAllCountries()
        {
            return _employeeDbContext.Country.ToList();
        }
        [HttpPost]
        [Route("CountrySearch")]
        public IEnumerable<CountryModel> GetCountrybyName(CountryModel con)
        {
            var query = _employeeDbContext.Country.AsQueryable();

            if (!string.IsNullOrEmpty(con.Name))
            {
                query = query.Where(coun => coun.Name.Contains(con.Name));
            }
            return query.ToList();
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class Product : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public Product(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }
        [HttpGet]
        [Route("Product")]
        public IEnumerable<dynamic> GetAllProduts()
        {
            return _employeeDbContext.Products.ToList();
        }

        [HttpGet]
        [Route("ProductbyId")]
        public ActionResult<ProductModel> GetProductbyId(int id)
        {
            var query = _employeeDbContext.Products.FirstOrDefault(p => p.id == id);
            if (id == null)
            {
                return NotFound();
            }
            return Ok(query);
        }

        [HttpGet]
        [Route("Productbytitle")]
        public IEnumerable<ProductModel> GetProductbyTitle(string productdata)
        {
            var query = _employeeDbContext.Products.AsQueryable();

            if (!string.IsNullOrEmpty(productdata))
            {
                query = query.Where(Prod => Prod.title.Contains(productdata));
            }
            return query.ToList();
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class Cart : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public Cart(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }
        [HttpGet]
        [Route("CartList")]
        public IEnumerable<dynamic> GetCartList()
        {
            return _employeeDbContext.Cart.ToList();
        }
        [HttpPost]
        [Route("AddCart")]
        public IActionResult AddCart([FromBody] CartModel cart)
        {
            if (cart == null)
            {
                return BadRequest("Cart data is null");
            }
            var existingCart = _employeeDbContext.Cart.FirstOrDefault(c => c.UserId == cart.UserId);

            if (existingCart.ProductId == cart.ProductId)
            {
                existingCart.ProductId = cart.ProductId;
                existingCart.Quantity = cart.Quantity+1;
                existingCart.TotalPrice = cart.TotalPrice;
                _employeeDbContext.Cart.Update(existingCart);
            }
            else
            {
                // Assign a new id
                var CartWithHighestId = _employeeDbContext.Cart.OrderByDescending(e => e.id).FirstOrDefault();
                cart.id = (CartWithHighestId != null) ? CartWithHighestId.id + 1 : 1;

                // Add new cart
                _employeeDbContext.Cart.Add(cart);
            }
            _employeeDbContext.SaveChanges();
            var updatedCart = _employeeDbContext.Cart.ToList();
            return Ok(updatedCart);
        }
    }
    [ApiController]
    [Route("[controller]")]
    public class Users : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public Users(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }
        [HttpGet]
        [Route("UserList")]
        public IEnumerable<dynamic> GetUsertList()
        {
            return _employeeDbContext.Users.ToList();
        }
        [HttpPost]
        [Route("AddUser")]
        public IActionResult AddUser([FromBody] UserModel User)
        {
            if (User == null)
            {
                return BadRequest("Users data is null");
            }
            var newUser = new UserModel
            {
                name = User.name,
                email = User.email,
                password_hash = User.password_hash,
                created_on = DateTime.Now,
                updated_on = DateTime.Now,
                role_id = User.role_id
            };
            _employeeDbContext.Users.Add(newUser);
            _employeeDbContext.SaveChanges();
            var addedUser = _employeeDbContext.Users.Find(newUser.id);
            var addUser = _employeeDbContext.Users.ToList();
            return Ok(addUser);
        }
    }
    [ApiController]
    [Route("[controller]")]
    public class Login : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public Login(EmployeeDbContext dbContext)
        {
            _employeeDbContext = dbContext;
        }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Logins ([FromBody] LoginDto login)
        {
            var user = await _employeeDbContext.Users.FirstOrDefaultAsync(u => u.email == login.email && u.password_hash == login.password);
            if (user == null)
            {
                return Unauthorized("Invaild email or password");
                bool isPasswordVaild = BCrypt.Net.BCrypt.Verify(login.password, user.password_hash);
                if (isPasswordVaild) { return Unauthorized("Invald email or password"); }
            }
            return Ok(new { message = "Login Sucessful" });
        }
    }
}
[ApiController]
[Route("[controller]")]
public class Billing : ControllerBase
{
    private readonly EmployeeDbContext _employeeDbContext;
    public Billing(EmployeeDbContext dbContext)
    {
        _employeeDbContext = dbContext;
    }
    [HttpGet]
    [Route("Billing")]
    public IEnumerable<dynamic> BillingDetails()
    {
        return _employeeDbContext.BillingDetails.ToList();
    }
    [HttpPost]
    [Route("Addaddress")]
    public IActionResult AddAddress([FromBody] BillingDetails addbill)
    {
        if (BillingDetails == null)
        {
            return BadRequest("Bill data is null");
        }
        var newaddbill = new BillingDetails
        {
            user_id= addbill.user_id,
            full_name=addbill.full_name,
            email=addbill.email,
            phone_number=addbill.phone_number,
            address_line1=addbill.address_line1,
            address_line2=addbill.address_line2,
            city=addbill.city,
            state=addbill.state,
            zip_code=addbill.zip_code,
            country=addbill.country,
            payment_method=addbill.payment_method,
            card_number=addbill.card_number,
            card_expiry_month=addbill.card_expiry_month,
            card_expiry_year=addbill.card_expiry_year,
            card_cvc=addbill.card_cvc,
            billing_amount=addbill.billing_amount,
            currency=addbill.currency,
            payment_status=addbill.payment_status,
            transaction_id=addbill.transaction_id,
            billing_date=addbill.billing_date,
            additional_notes=addbill.additional_notes
        };
        _employeeDbContext.BillingDetails.Add(newaddbill);
        _employeeDbContext.SaveChanges();
        var billingDetails = _employeeDbContext.BillingDetails.Find(newaddbill.billing_id);
        var billingDetails1 = _employeeDbContext.BillingDetails.ToList();
        return Ok(billingDetails);
    }
}