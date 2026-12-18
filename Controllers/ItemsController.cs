using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private static readonly List<ItemDto> Items = new()
        {
            new ItemDto { Id = 1, Name = "Sample Item 1" },
            new ItemDto { Id = 2, Name = "Sample Item 2" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<ItemDto>> GetAll() => Ok(Items);

        [HttpGet("{id}")]
        public ActionResult<ItemDto> GetById(int id)
        {
            var item = Items.FirstOrDefault(x => x.Id == id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public ActionResult<ItemDto> Create(ItemDto newItem)
        {
            newItem.Id = Items.Count > 0 ? Items.Max(x => x.Id) + 1 : 1;
            Items.Add(newItem);
            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ItemDto updatedItem)
        {
            var item = Items.FirstOrDefault(x => x.Id == id);
            if (item is null) return NotFound();
            item.Name = updatedItem.Name;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = Items.FirstOrDefault(x => x.Id == id);
            if (item is null) return NotFound();
            Items.Remove(item);
            return NoContent();
        }
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
