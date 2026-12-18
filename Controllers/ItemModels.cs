

namespace AspNetCoreWebApi.Controllers
{
    using System.ComponentModel.DataAnnotations;

    namespace AspNetCoreWebApi.Controllers
    {
        public class ItemDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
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
}
