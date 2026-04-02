using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.controllers
{
    public class AccountController1 : Controller
      {
           

        public AccountController1()
        {
        }

        public IActionResult Index(Register)
        {
            return View();
        }
    }
}
