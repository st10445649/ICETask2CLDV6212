using AzureTableMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace AzureTableMVC.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TableStorageService _storageService;

        public CustomerController(TableStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string email, string phoneNumber)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phoneNumber))
            {
                ViewBag.Message = "Both fields are required!";
                return View();
            }

            await _storageService.AddCustomerAsync(email, phoneNumber);
            ViewBag.Message = "Customer saved to Azure Table Storage!";
            return View();
        }
    }
}