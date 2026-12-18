using Microsoft.AspNetCore.Http;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreWebApi.Controllers
{
    [Route("api/v2/items")]
    [ApiController]
    public class ItemsV2Controller : ControllerBase
    {
        private static readonly ConcurrentDictionary<int, ItemDto> Items = new(
            new[]
            {
                new KeyValuePair<int, ItemDto>(1, new ItemDto { Id = 1, Name = "Book A" }),
                new KeyValuePair<int, ItemDto>(2, new ItemDto { Id = 2, Name = "Book B" })
            });

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ItemDto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ItemDto>> GetAll()
        {
            var orderedItems = Items.Values.OrderBy(x => x.Id).ToList();
            return Ok(orderedItems);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ItemDto> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Item id must be a positive integer.");
            }

            if (!Items.TryGetValue(id, out var item))
            {
                return NotFound($"No item exists with id {id}.");
            }

            return Ok(item);
        }
    }
}