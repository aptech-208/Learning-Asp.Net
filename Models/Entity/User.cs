using Practice.Models.Enum;

namespace Practice.Models.Entity
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public UserRoles roles { get; set; } = UserRoles.User;

        public UserStatus status { get; set; } = UserStatus.Active;
    }
}
