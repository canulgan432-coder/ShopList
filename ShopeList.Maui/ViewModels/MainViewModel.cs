using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopeList.Maui.Data;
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
            //Items = new ObservableCollection<ShopListItem>();
            //LoadData();
            LoadItemsAsync();
        }

        //public void LoadData()
        //{
        //    Items.Add
        //        (new ShopListItem
        //        {
        //            Nombre = "Leche",
        //            Cantidad = 9,
        //            Comprado = false
        //        }
        //        );
        //    Items.Add
        //       (new ShopListItem
        //       {
        //           Nombre = "Pan",
        //           Cantidad = 8,
        //           Comprado = true
        //       }
        //       );
        //    Items.Add
        //       (new ShopListItem
        //       {
        //           Nombre = "Mantequilla",
        //           Cantidad = 7,
        //           Comprado = false
        //       }
        //       );
        //}

            private async Task LoadItemsAsync()
            {
            var allItems = await AppSqliteDatabase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
            }

        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(
                nameof(ItemDetailPage),
                parameters: new Dictionary<string, object>
                {
                    { "Item",item } 
                });
        }

        [RelayCommand]

        private async Task ShowNewFormAsync() 
        {

            await Shell.Current.GoToAsync(
                nameof(EditItemPage),
                parameters: new Dictionary<string, object>
            {
                { "Item", new ShopListItem() },

                    {"RefreshParentAction", RefreshAddeAction }

             });
        }



        


        [RelayCommand]
        private async Task DeleteItem(ShopListItem item)
        {
            //Eliminar el articulo de la base de la base de datos
            await AppSqliteDatabase.DeleteAsync(item);
            //Eliminar el articulo de ObservableCollection
            Items.Remove(item);
        }

        protected async Task RefreshAddeAction(ShopListItem item)
        {
            Items.Add(item);
        }

    }
}

