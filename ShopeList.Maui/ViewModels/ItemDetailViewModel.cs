using CommunityToolkit.Mvvm.ComponentModel;
using ShopeList.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopeList.Maui.ViewModels
{
    public partial class ItemDetailViewModel
        :ObservableObject, IQueryAttributable
    {
        [ObservableProperty]

            private ShopListItem _item;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem) item;
            }
        }
    }
}
