namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class UserRoleViewModel
    {
        public Guid UserId { get; set; }
        public string? Email { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
