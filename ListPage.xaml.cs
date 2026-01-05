using Microsoft.Maui.Controls;
using KolumbanBrigittaLab7.Models;
namespace KolumbanBrigittaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
            var slist = (ShopList)BindingContext;
            slist.Date = DateTime.UtcNow;

            if (ShopPicker.SelectedItem != null)
            {
                Shop selectedShop = ShopPicker.SelectedItem as Shop;
                slist.ShopID = selectedShop.ID;
            }
            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem == null)
            return;

        var product = listView.SelectedItem as Product;
        var shopList = (ShopList)BindingContext;

        
        var listProducts = await App.Database
            .GetListProductsForDeleteAsync(shopList.ID);

        var lp = listProducts
            .FirstOrDefault(x => x.ProductID == product.ID);

        if (lp != null)
            await App.Database.DeleteListProductAsync(lp);

        listView.ItemsSource =
            await App.Database.GetListProductsAsync(shopList.ID);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();

        ShopPicker.ItemsSource = items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        if (shopl.ShopID != 0)
        {
            ShopPicker.SelectedItem =
                items.FirstOrDefault(s => s.ID == shopl.ShopID);
        }

        listView.ItemsSource =
            await App.Database.GetListProductsAsync(shopl.ID);
    }
}