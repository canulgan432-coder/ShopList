using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopeList.Maui.Models;
using ShopeList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopeList.Maui.ViewModels
{
  public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;

        public MainViewModel()
        {
            Items = new ObservableCollection<ShopListItem>();
            LoadData();
        }

        public void LoadData()
        {
            Items.Add
                (new ShopListItem
                {
                    Nombre = "Leche",
                    Cantidad = 9,
                    Comprado = false
                }
                );
            Items.Add
               (new ShopListItem
               {
                   Nombre = "Pan",
                   Cantidad = 8,
                   Comprado = true
               }
               );
            Items.Add
               (new ShopListItem
               {
                   Nombre = "Mantequilla",
                   Cantidad = 7,
                   Comprado = false
               }
               );
        }

        [RelayCommand]

        private async Task ShowNewFormAsync() 
        {

            await Shell.Current.GoToAsync(nameof(EditItemPage));
        }
    }
}
