using Microsoft.AspNetCore.Mvc;
using ATMCustomerCrudTask24thOct.Models;
using ATMCustomerCrudTask24thOct.Repository;

namespace ATMCustomerCrudTask24thOct.Controllers
{
    public class CustomersController : Controller
    {
        private readonly IBankRepository _repository;

        public CustomersController(IBankRepository repository)
        {
            _repository = repository;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _repository.GetAllCustomersAsync();
            return View(customers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _repository.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var newCustomer = await _repository.AddCustomerAsync(customer);
                TempData["SuccessMessage"] = $"Customer created successfully! A savings account has been automatically created.";
                return RedirectToAction(nameof(Details), new { id = newCustomer.Id });
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _repository.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var updatedCustomer = await _repository.UpdateCustomerAsync(customer);
                if (updatedCustomer == null)
                {
                    return NotFound();
                }
                TempData["SuccessMessage"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Details), new { id = updatedCustomer.Id });
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _repository.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _repository.DeleteCustomerAsync(id);
            if (!result)
            {
                return NotFound();
            }
            TempData["SuccessMessage"] = "Customer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Additional action to create additional accounts for existing customers
        [HttpPost]
        public async Task<IActionResult> CreateAdditionalAccount(int customerId, string accountType)
        {
            try
            {
                var account = await _repository.CreateAccountAsync(customerId, accountType);
                TempData["SuccessMessage"] = $"New {accountType} account created successfully! Account Number: {account.AccountNumber}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = customerId });
        }
    }
}