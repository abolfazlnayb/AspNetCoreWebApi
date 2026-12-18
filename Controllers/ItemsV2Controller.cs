using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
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

        private static int _nextId = 2;

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ItemDto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ItemDto>> GetAll()
        {
            var orderedItems = Items.Values.OrderBy(x => x.Id).ToList();
            return Ok(orderedItems);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<ItemDto> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(CreateError("Invalid id", "Item id must be a positive integer."));
            }

            if (!Items.TryGetValue(id, out var item))
            {
                return NotFound(CreateError("Item not found", $"No item exists with id {id}."));
            }

            return Ok(item);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<ItemDto> Create([FromBody] ItemCreateRequest request)
        {
            if (request is null)
            {
                return BadRequest(CreateError("Invalid payload", "Request body cannot be empty."));
            }

            var normalizedName = (request.Name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return BadRequest(CreateError("Validation failed", "Name cannot be empty or whitespace."));
            }

            var newId = Interlocked.Increment(ref _nextId);
            var createdItem = new ItemDto
            {
                Id = newId,
                Name = normalizedName
            };

            Items[newId] = createdItem;

            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] ItemUpdateRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(CreateError("Invalid id", "Item id must be a positive integer."));
            }

            if (request is null)
            {
                return BadRequest(CreateError("Invalid payload", "Request body cannot be empty."));
            }

            if (request.Id.HasValue && request.Id.Value != id)
            {
                return BadRequest(CreateError(
                    "Id mismatch",
                    $"Route id ({id}) does not match body id ({request.Id.Value})."));
            }

            var normalizedName = (request.Name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return BadRequest(CreateError("Validation failed", "Name cannot be empty or whitespace."));
            }

            if (!Items.TryGetValue(id, out var existingItem))
            {
                return NotFound(CreateError("Item not found", $"Cannot update: no item exists with id {id}."));
            }

            Items[id] = new ItemDto
            {
                Id = existingItem.Id,
                Name = normalizedName
            };

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(CreateError("Invalid id", "Item id must be a positive integer."));
            }

            if (!Items.TryRemove(id, out _))
            {
                return NotFound(CreateError("Item not found", $"Cannot delete: no item exists with id {id}."));
            }

            return NoContent();
        }

        private ProblemDetails CreateError(string title, string detail)
        {
            return new ProblemDetails
            {
                Title = title,
                Detail = detail,
                Instance = HttpContext.Request.Path
            };
        }
    }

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