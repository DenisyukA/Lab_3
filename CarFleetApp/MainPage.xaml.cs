using CarFleetApp.Models;
using CarFleetApp.Services;

namespace CarFleetApp
{
    public partial class MainPage : ContentPage
    {
        private readonly CarRepository _repository;

        public MainPage()
        {
            InitializeComponent();
            _repository = new CarRepository();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadCarsAsync();
        }

        private async Task LoadCarsAsync()
        {
            var cars = await _repository.GetCarsAsync();
            CarsListView.ItemsSource = cars;
        }

        private async void OnAddCarClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new CarDetailPage());
        }

        private async void OnCarTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is Car selectedCar)
            {
                await Navigation.PushAsync(new CarDetailPage(selectedCar));
            }
        }

        private async void OnDeleteCarClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Car carToDelete)
            {
                bool confirm = await DisplayAlert("Підтвердження", $"Видалити {carToDelete.Brand} {carToDelete.Model}?", "Так", "Ні");
                if (confirm)
                {
                    await _repository.DeleteCarAsync(carToDelete);
                    await LoadCarsAsync();
                }
            }
        }
    }
}