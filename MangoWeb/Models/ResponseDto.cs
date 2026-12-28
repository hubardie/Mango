using Mango.Web.Models.Dtos;
using Newtonsoft.Json;

namespace Mango.Web.Models
{
    public class ResponseDto
    {
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessages { get; set; }

        public T? GetResult<T>() =>    
                JsonConvert.DeserializeObject<T>(Convert.ToString(Result) ?? string.Empty);
    }
}
