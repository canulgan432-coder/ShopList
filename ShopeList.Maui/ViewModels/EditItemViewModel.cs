using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopeList.Maui.Data;
using ShopeList.Maui.Models;

namespace ShopeList.Maui.ViewModels
{
    public partial class EditItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]

        private ShopListItem _item;

        public Func<ShopListItem, Task> RefreshParentAction {  get; set; }


        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
            }
            if (query.TryGetValue("RefreshParentAction", out var refreshParentAction))
            {
                RefreshParentAction = (Func<ShopListItem, Task>)refreshParentAction;
            }
            query.Clear();
        }

        [RelayCommand]
        public async Task SaveAsync()
        {

            //Guarda el nuevo articulo en la base de datos de la lista de compras 
            await AppSqliteDatabase.AddAsyc(Item);
            //Agregar el nuevo ar
            await RefreshParentAction(Item);
            await Shell.Current.GoToAsync("..");
        }
    }
}
