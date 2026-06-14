using SQLite;
using CarFleetApp.Models;

namespace CarFleetApp.Services
{
    public class CarRepository
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;

        public CarRepository()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "car_fleet.db3");
        }

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);
            await _database.CreateTableAsync<Car>();
        }

        public async Task<List<Car>> GetCarsAsync()
        {
            await InitAsync();
            return await _database!.Table<Car>().ToListAsync();
        }

        public async Task<Car> GetCarByIdAsync(int id)
        {
            await InitAsync();
            return await _database!.Table<Car>().Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveCarAsync(Car car)
        {
            await InitAsync();

            if (car.Id != 0)
            {
                return await _database!.UpdateAsync(car);
            }
            else
            {
                return await _database!.InsertAsync(car);
            }
        }

        public async Task<int> DeleteCarAsync(Car car)
        {
            await InitAsync();
            return await _database!.DeleteAsync(car);
        }
    }
}