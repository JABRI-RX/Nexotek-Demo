namespace Nexotek.api.Entities.DTO.Login
{
    public record ResponseDTO <T>
    {
        public bool IsSuccess { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
    }
}
