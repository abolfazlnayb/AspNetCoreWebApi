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
        [HttpPost]
        [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ItemDto> Create([FromBody] ItemCreateRequest request)
        {
            if (request is null)
            {
                return BadRequest("Request body cannot be empty.");
            }

            var normalizedName = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return BadRequest("Name cannot be empty or whitespace.");
            }

            if (normalizedName.Length < 2 || normalizedName.Length > 100)
            {
                return BadRequest("Name must be between 2 and 100 characters.");
            }

            var newId = Interlocked.Increment(ref _nextId);
            if (newId <= 0)
            {
                return BadRequest("Generated item id must be a positive integer.");
            }

            var createdItem = new ItemDto
            {
                Id = newId,
                Name = normalizedName
            };

            if (!Items.TryAdd(newId, createdItem))
            {
                return Conflict($"An item with id {newId} already exists.");
            }

            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);




              public class ItemCreateRequest
        {
            [Required(ErrorMessage = "Name is required.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
            public string Name { get; set; } = string.Empty;
        }
        public class ItemUpdateRequest
        {
            public int? Id { get; set; }

            [Required(ErrorMessage = "Name is required.")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
            public string Name { get; set; } = string.Empty;
        }
    }
}