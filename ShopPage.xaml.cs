using KolumbanBrigittaLab7.Models;
using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;
namespace KolumbanBrigittaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        await LocalNotificationCenter.Current.RequestNotificationPermission();
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat" };
            var location = locations?.FirstOrDefault();
            // var myLocation = await Geolocation.GetLocationAsync();
            var myLocation = new Location(46.7731796289, 23.6213886738);
            var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);
            if (distance < 4)
                 {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = address,
                Android =
                 {
                    ChannelId = "shopping_channel"
                 },
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
            }
            await Map.OpenAsync(location, options);
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
       
        var shop = (Shop)BindingContext;

        if (shop == null)
            return;

        
        bool response = await DisplayAlert(
            "Confirm",
            "Are you sure you want to delete this store?",
            "Yes",
            "No");

        if (!response)
            return;

        await App.Database.DeleteShopAsync(shop);

  
        await Navigation.PopAsync();
    }


}