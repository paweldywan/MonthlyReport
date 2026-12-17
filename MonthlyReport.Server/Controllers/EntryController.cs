using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonthlyReport.BLL.Interfaces;
using MonthlyReport.BLL.Models;
using MonthlyReport.BLL.Models.Filter;
using System.Security.Claims;

namespace MonthlyReport.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EntryController(IEntryService entryService) : ControllerBase
    {
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Authenticated user has no identifier claim.");

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] EntryFilter filter)
        {
            var result = await entryService.Get(filter, CurrentUserId);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post(EntryCreateRequest request)
        {
            await entryService.Add(request, CurrentUserId);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await entryService.Delete(id, CurrentUserId);

            return deleted ? NoContent() : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Put(EntryUpdateRequest request)
        {
            var updated = await entryService.Update(request, CurrentUserId);

            return updated ? NoContent() : NotFound();
        }
    }
}
