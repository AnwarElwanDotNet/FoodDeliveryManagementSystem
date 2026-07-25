namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class EditUserRoleViewModel
    {
        public Guid UserId { get; set; }
        public string? Email { get; set; }
        public List<string> AllRoles { get; set; } = new List<string>();
        public IList<string> SelectedRoles { get; set; } = new List<string>();
    }
}
