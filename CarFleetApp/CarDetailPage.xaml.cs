using CarFleetApp.Models;
using CarFleetApp.Services;

namespace CarFleetApp
{
    public partial class CarDetailPage : ContentPage
    {
        private readonly Car _currentCar;
        private readonly CarRepository _repository;

        public CarDetailPage()
        {
            InitializeComponent();
            _repository = new CarRepository();
            _currentCar = new Car();
        }

        public CarDetailPage(Car car)
        {
            InitializeComponent();
            _repository = new CarRepository();
            _currentCar = car;

            BrandEntry.Text = car.Brand;
            ModelEntry.Text = car.Model;
            YearEntry.Text = car.Year.ToString();
            PlateEntry.Text = car.LicensePlate;
            MileageEntry.Text = car.Mileage.ToString();
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(BrandEntry.Text) || string.IsNullOrWhiteSpace(ModelEntry.Text))
                {
                    await DisplayAlert("Помилка в опрацюванні запиту", "Поля 'Марка' та 'Модель' обов'язкові для заповнення!", "ОК");
                    return;
                }

                if (!int.TryParse(YearEntry.Text, out int year) || year < 1900 || year > 2027)
                {
                    await DisplayAlert("Помилка в опрацюванні запиту", "Введіть коректний рік випуску (1900-2027)!", "ОК");
                    return;
                }

                if (!double.TryParse(MileageEntry.Text, out double mileage) || mileage < 0)
                {
                    await DisplayAlert("Помилка в опрацюванні запиту", "Введіть коректне значення пробігу!", "ОК");
                    return;
                }

                _currentCar.Brand = BrandEntry.Text;
                _currentCar.Model = ModelEntry.Text;
                _currentCar.Year = year;
                _currentCar.LicensePlate = PlateEntry.Text;
                _currentCar.Mileage = mileage;

                await _repository.SaveCarAsync(_currentCar);
                await Navigation.PopAsync();
            }
            catch (Exception)
            {
                await DisplayAlert("Помилка", "Сталася помилка під час опрацювання запиту.", "ОК");
            }
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}