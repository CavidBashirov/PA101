using AspNetProject.ViewModels.Accounts;

namespace AspNetProject.ViewModels
{
    public class HeaderVM
    {
        public Dictionary<string,string> Settings { get; set; }
        public UserUIVM CurrentUser { get; set; }
    }
}
