namespace Project.Domain.Routes.BaseRouter;

public partial class Router
{
    public class OrderRouter : Router
    {
        private const string Prefix = Rule + "Orders";
        public const string Add = Prefix + "/";
        public const string GetAll = Prefix + "/";
        public const string GetById = Prefix + "/{id}";
    }
}
