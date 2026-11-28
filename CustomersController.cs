using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private static readonly List<Customer> _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName = "Nguy?n V?n A", PhoneNumber = "0901122334", Address = "Qu?n 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Tr?n Th? B", PhoneNumber = "0918877665", Address = "Qu?n 3, TP. HCM", RewardPoints = 50, MembershipRank = "B?c" },
            new Customer { CustomerId = 3, CustomerName = "Lê V?n C", PhoneNumber = "0983344556", Address = "Qu?n Gò V?p, TP. HCM", RewardPoints = 10, MembershipRank = "Chu?n" },
            new Customer { CustomerId = 4, CustomerName = "Ph?m H?ng Nhung", PhoneNumber = "0988456789", Address = "Qu?n Bình Th?nh, TP. HCM", RewardPoints = 520, MembershipRank = "B?ch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Qu?n Phú Nhu?n, TP. HCM", RewardPoints = 80, MembershipRank = "B?c" }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(_customers);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm th?y khách hàng!" });
            return Ok(customer);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nh?p tên ho?c s? ?i?n tho?i c?n tìm!" });

            var result = _customers
                .Where(c => c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || c.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
                return BadRequest(new { message = "Tên khách hàng và s? ?i?n tho?i không ???c ?? tr?ng!" });

            if (_customers.Any(c => c.PhoneNumber == newCustomer.PhoneNumber))
                return Conflict(new { message = "S? ?i?n tho?i này ?ã t?n t?i trong h? th?ng!" });

            newCustomer.CustomerId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;
            _customers.Add(newCustomer);
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm th?y khách hàng c?n s?a!" });

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm th?y khách hàng c?n xóa!" });

            _customers.Remove(customer);
            return NoContent();
        }
    }
}
