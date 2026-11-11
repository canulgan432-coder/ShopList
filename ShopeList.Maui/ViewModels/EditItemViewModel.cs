using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopeList.Maui.Models;

namespace ShopeList.Maui.ViewModels
{
    public partial class EditItemViewModel : ObservableObject
    {
        [ObservableProperty]

        private ShopListItem _item;

        [RelayCommand]
        public async Task SaveAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
