using Practice.Models.Enum;

namespace Practice.Models.Entity
{
    public class Users
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public UsersRoles roles { get; set; } = UsersRoles.User;

        public UsersStatus status { get; set; } = UsersStatus.Active;
    }
}
