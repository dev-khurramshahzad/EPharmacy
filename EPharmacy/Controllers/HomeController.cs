using EPharmacy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EPharmacy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DbEpharmacyContext _db;
        public static List<CartItem> CartData = new List<CartItem>();
        public static Models.User LoginCustomer;
        decimal? total = 0;

        public HomeController(ILogger<HomeController> logger, DbEpharmacyContext context)
        {
            _logger = logger;
            _db = context; // Fixed redundant initialization
        }
        public IActionResult ByCompany(int companyId)
        {

            var company = _db.Companies.Find(companyId);
            var medicines = _db.Medicines
                .Where(m => m.CompanyFid == companyId)
                .ToList();

            ViewBag.CompanyName = company?.CompanyName ?? "Unknown Company";

            return View(medicines);
        }



        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _db.Categories.ToListAsync();
            return View(categories);
        }

        public IActionResult Medicines(int? id)
        {
            var medicines = _db.Medicines
                .Include(m => m.CategoryF)
                .Include(m => m.CompanyF)
                .ToList();

            return View(medicines);
        }

        public IActionResult Cart()
        {
            return View(CartData);
        }


        public IActionResult AddtoCart(int id)
        {


            var p = _db.Medicines.Include(x => x.CompanyF).Include(x => x.CategoryF).FirstOrDefault(x => x.MedicineId == id);
            if (CheckForExistingItem(id) == -1)
            {
                CartData.Add(new CartItem { medicine = p, quantity = 1 });
            }
            else
            {
                CartData[CheckForExistingItem(id)].quantity++;
            }
            return RedirectToAction("Cart");
        }
        int CheckForExistingItem(int id)
        {
            int FoundIndex = -1;
            for (int i = 0; i < CartData.Count; i++)
            {
                if (id == CartData[i].medicine.MedicineId)
                {
                    FoundIndex = i;
                }
            }
            return FoundIndex;
        }

        public IActionResult QtyPlus(int id)
        {

            CartData[CheckForExistingItem(id)].quantity++;
            return RedirectToAction("Cart");
        }

        public IActionResult QtyMinus(int id)
        {
            if (CartData[CheckForExistingItem(id)].quantity <= 1)
            {
                TempData["Title"] = "Quantity not decreased";
                TempData["Message"] = "Quantity cannot be less than 1.";
                TempData["Icon"] = "warning";
                return Redirect("/Home/Cart");
            }
            CartData[CheckForExistingItem(id)].quantity--;
            return RedirectToAction("Cart");
        }

        public IActionResult Remove(int id)
        {

            CartData.RemoveAt(CheckForExistingItem(id));

            return RedirectToAction("Cart");
        }

        public IActionResult Checkout(string PaymentMethod, string GrandTotal)
        {

            LoginCustomer = _db.Users.FirstOrDefault();

            if (LoginCustomer == null)
            {
                TempData["Title"] = "User is not Login";
                TempData["Message"] = "You must be login to checkout.";
                TempData["Icon"] = "warning";
                return Redirect("/Home/Cart");
            }


            foreach (var item in CartData)
            {
                total = total + item.medicine.Price;
            }

            Order order = new Order()
            {

                UserFid = LoginCustomer.UserId,
                CreatedAt = DateTime.Now.Date,
                OrderStatus = "Pending",
                TotalAmount = decimal.Parse(GrandTotal),
                 ShippingAddress = PaymentMethod
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            int lastOrderID = _db.Orders.Max(x => x.OrderId);

            for (int i = 0; i < CartData.Count; i++)
            {
                OrderItem orderDetail = new OrderItem
                {
                    OrderFid = lastOrderID,
                    MedicineFid = CartData[i].medicine.MedicineId,
                    Quantity = CartData[i].quantity,
                    Price = CartData[i].medicine.Price,
                };

                _db.OrderItems.Add(orderDetail);
                _db.SaveChanges();

            }

            TempData["Title"] = "Order Placed";
            TempData["Message"] = "Order placed";
            TempData["Icon"] = "success";



            return Redirect("/Home/OrderConfirmed/"+order.OrderId);

        }

        public IActionResult OrderConfirmed(int id)
        {

            var order = _db.Orders
               .Include(o => o.OrderItems)
               .ThenInclude(oi => oi.MedicineF)
               .FirstOrDefault(o => o.OrderId == id);


            ViewBag.OrderItems = _db.OrderItems
               .Include(o => o.MedicineF)
               .Where(o => o.OrderFid == order.OrderId).ToList();


           
            return View(order);
        }

        public IActionResult Companies()
        {
            var companies = _db.Companies.ToList();
            return View(companies);
        }

        public IActionResult MedicineDetail(int id)
        {
            var medicine = _db.Medicines
                .Include(m => m.CategoryF)
                .Include(m => m.CompanyF)
                .FirstOrDefault(m => m.MedicineId == id);

            if (medicine == null)
            {
                return NotFound(); // Or redirect to error page / show friendly message
            }

            return View(medicine);
        }
        [HttpPost]
        public IActionResult Add(int medicineId, int quantity, IFormFile prescriptionFile)
        {
            string filePath = null;

            if (prescriptionFile != null && prescriptionFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Prescriptions");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(prescriptionFile.FileName);
                var fullPath = Path.Combine(uploadsFolder, uniqueFileName);
                filePath = "/Prescriptions/" + uniqueFileName;

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    prescriptionFile.CopyTo(stream);
                }
            }

            // Find or create a pending order
            var order = _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderStatus == "Pending");

            if (order == null)
            {
                order = new Order
                {
                    OrderStatus = "Pending",
                    CreatedAt = DateTime.Now,
                    OrderItems = new List<OrderItem>()
                };
                _db.Orders.Add(order);
                _db.SaveChanges();
            }

            // Check if the medicine is already in the cart
            var existingItem = order.OrderItems.FirstOrDefault(oi => oi.MedicineFid == medicineId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var orderItem = new OrderItem
                {
                    OrderFid = order.OrderId,
                    MedicineFid = medicineId,
                    Quantity = quantity,
                    ImageUrl = filePath
                };

                _db.OrderItems.Add(orderItem);
            }

            _db.SaveChanges();

            return RedirectToAction("Cart");
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string txtName, string txtEmail, string txtPass, string txtCPass)
        {
            if (string.IsNullOrWhiteSpace(txtName) ||
                string.IsNullOrWhiteSpace(txtEmail) ||
                string.IsNullOrWhiteSpace(txtPass) ||
                string.IsNullOrWhiteSpace(txtCPass))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            if (txtPass != txtCPass)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            var existingUser = _db.Users.FirstOrDefault(u => u.Email == txtEmail);
            if (existingUser != null)
            {
                ViewBag.Error = "Email already registered.";
                return View();
            }

            User user = new User
            {
                FullName = txtName,
                Email = txtEmail,
                Password = txtPass // ⚠️ Use hashed password in production
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            ViewBag.Message = "Registration successful!";
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        public IActionResult Admin()
        {
            return View();
        }

        public IActionResult Services() => View();
        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Physician()
        {
            var physicians = _db.Physicians.ToList(); // Not null, even if empty
            return View(physicians);
        }


        public IActionResult TeamDetails()
        {
            return RedirectToAction("Team");
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult PhysicianDetails(int id)
        {
            var physician = _db.Physicians.FirstOrDefault(p => p.PhysicianId == id);

            if (physician == null)
            {
                return NotFound(); // or redirect to an error page
            }

            return View(physician);
        }
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
