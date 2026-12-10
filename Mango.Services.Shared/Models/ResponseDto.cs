namespace Mango.Services.Shared.Models
{
    public class ResponseDto
    {
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessages { get; set; }


    }
}
