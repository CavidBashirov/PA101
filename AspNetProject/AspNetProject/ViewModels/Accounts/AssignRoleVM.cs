namespace AspNetProject.ViewModels.Accounts
{
    public class AssignRoleVM
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public List<RoleCheckVM> Roles { get; set; } = new List<RoleCheckVM>();
    }

    public class RoleCheckVM
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
