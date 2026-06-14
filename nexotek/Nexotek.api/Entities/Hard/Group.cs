namespace Nexotek.api.Entities.Hard
{
    public class Group
    {
        public int Id{ get; set; }
        public string Name{ get; set; }
        public int? ParentGroupId { get; set; }

        public Group? ParentGroup{ get; set; } = null!;
        public ICollection<Group> Children { get; set; } = [];
        public ICollection<User> Users { get; set; } = [];
    }
}
