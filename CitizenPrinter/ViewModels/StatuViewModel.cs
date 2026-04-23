using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Media;

namespace CitizenPrinter.ViewModels
{
    public partial class StatuViewModel: ObservableRecipient
    {
        [ObservableProperty]
        private string? _statuName;

        [ObservableProperty]
        private Brush? _backColor;
    }
}
