using static Mango.Web.Utility.SD;

namespace Mango.Web.Models
{
    public class RequestDto
    {
        public object? Data { get; set; }
        public ApiType? ApiType { get; set; } = Utility.SD.ApiType.GET;
        public string? Url { get; set; }
        public ContentType? ContentType { get; set; } = Utility.SD.ContentType.Json;
    }
}
