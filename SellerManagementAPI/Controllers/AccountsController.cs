using Microsoft.AspNetCore.Mvc;
using SellerManagementAppService;
using SellerManagementModels;
using SellerManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace SellerManagementAPI.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly SellerAppService _sellerAppService;

        public AccountsController()
        {
            _sellerAppService = new SellerAppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<AccountViewModel>> GetAllAccounts()
        {
            var accounts = _sellerAppService.GetAccounts();

            var result = accounts.Select(a => new AccountViewModel
            {
                SellerName = a.SellerName,
                username = a.Username
            });

            return Ok(result);
        }

        [HttpGet("{username}")]
        public ActionResult<SellerModels> GetAccountByUsername(string username)
        {
            var account = _sellerAppService.SearchAccount(username);

            if (account == null)
            {
                return NotFound("Account not found.");
            }

            return Ok(account);
        }

        [HttpPost]
        public IActionResult CreateAccount([FromBody] SellerModels seller)
        {
            if (seller == null)
            {
                return BadRequest("Seller data is required.");
            }

            var created = _sellerAppService.CreateAccount(seller);

            if (!created)
            {
                return Conflict("Username already exists or invalid data.");
            }

            return CreatedAtAction(
                nameof(GetAccountByUsername),
                new { username = seller.Username },
                seller
            );
        }

        [HttpPatch("{username}")]
        public IActionResult UpdateAccount(string username, [FromBody] SellerModels seller)
        {
            if (seller == null)
            {
                return BadRequest("Seller data is required.");
            }

            var updated = _sellerAppService.UpdateAccount(username, seller);

            if (!updated)
            {
                return NotFound("Account not found.");
            }

            var updatedAccount = _sellerAppService.SearchAccount(seller.Username);

            return Ok(updatedAccount);
        }

        [HttpDelete("{username}")]
        public IActionResult DeleteAccount(string username)
        {
            var account = _sellerAppService.SearchAccount(username);

            if (account == null)
            {
                return NotFound("Account not found.");
            }

            _sellerAppService.DeleteAccount(username);

            return Ok(new AccountViewModel
            {
                SellerName = account.SellerName,
                username = account.Username
            });
        }
    }
}