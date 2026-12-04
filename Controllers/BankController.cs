using Microsoft.AspNetCore.Mvc;

namespace BankAppUsingController.Controllers
{
    [Controller]
    public class BankController : Controller
    {
        [Route("/")]
        public IActionResult Home()
        {
            return Content("Welcome to the Best Bank", "text/plain");

        }
        [Route("/account-details")]
        public IActionResult AccountDetails()
        {
            var account = new { AccountNumber = 1001, AccountHolderName = "Example Name", CurrentBalance = 5000 };

            return Json(account);
        }
        [Route("/account-statement")]
        public IActionResult AccountStatement()
        {
            
            var path = Path.Combine(@"C:\Users\User\Desktop\MyProjects\ASP.NET CORE\BankAppUsingController\wwwroot", "final+344.pdf");
            byte[] bytes = System.IO.File.ReadAllBytes(path);

            return new FileContentResult(bytes, "application/pdf");

        }
        [Route("/get-current-balance/{accountNumber:int?}")]
        public IActionResult GetCurrentAccountBalance()
        {
            var account = new { AccountNumber = 1001, AccountHolderName = "Example Name", CurrentBalance = 5000 };

            if (string.IsNullOrEmpty(Request.RouteValues["accountNumber"]?.ToString()))
            {
                return NotFound("Account Number should be supplied");
            }
            int accountNumber = Convert.ToInt32(Request.RouteValues["accountNumber"]);

            if(accountNumber != 1001)
            {
                return BadRequest("Account Number should be 1001");
            }

            return Content(account.CurrentBalance.ToString(), "text/plain");
        }
    }
}
