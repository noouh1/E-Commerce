namespace Project.Domain.Routes.BaseRouter;

public partial class Router
{
    public class AuthRouter : Router
    {
        public const string Prefix = Rule + "Auth";
        public const string Login = Prefix + "/login";
        public const string Register = Prefix + "/register";
    }
}
