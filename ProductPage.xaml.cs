using Microsoft.Maui.Controls;
using KolumbanBrigittaLab7.Models;

namespace KolumbanBrigittaLab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;

    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist;
    }

    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem != null)
        {
            var p = listView.SelectedItem as Product;

            var lp = new ListProduct
            {
                ShopListID = sl.ID,
                ProductID = p.ID
            };

            await App.Database.SaveListProductAsync(lp);
            await Navigation.PopAsync();
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        await App.Database.DeleteProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }
}
