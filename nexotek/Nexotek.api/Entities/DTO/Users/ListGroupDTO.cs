namespace Nexotek.api.Entities.DTO.Users
{
    public class ListGroupDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public IList<ListGroupDTO> Children { get; set; } = [];
    }
}
