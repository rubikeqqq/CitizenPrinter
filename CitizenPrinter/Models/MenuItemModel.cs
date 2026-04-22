using CommunityToolkit.Mvvm.ComponentModel;

namespace CitizenPrinter.Models
{
    public class MenuItemModel : ObservableObject
    {
        public string? Name { get; set; }

        public ObservableObject? ViewModel { get; set; }
    }
}
