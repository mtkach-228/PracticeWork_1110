using System.Collections.ObjectModel;
using System.Threading.Tasks;
using PracticeWork_10.Models;
using PracticeWork_10.Services;

namespace PracticeWork_10.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly RestService _restService;

        public MainViewModel()
        {
            _restService = new RestService();
            Plants = new ObservableCollection<Plant>();
            // Завантажуємо дані при старті
            _ = ReloadPlants();
        }

        public ObservableCollection<Plant> Plants { get; set; }

        // Поля для створення нової рослини
        private string _newSpecies;
        public string NewSpecies
        {
            get => _newSpecies;
            set => SetProperty(ref _newSpecies, value);
        }

        private string _newWaterNeeds;
        public string NewWaterNeeds
        {
            get => _newWaterNeeds;
            set => SetProperty(ref _newWaterNeeds, value);
        }

        // Метод завантаження/оновлення списку
        public async Task ReloadPlants()
        {
            try
            {
                var items = await _restService.GetPlantsAsync();
                Plants.Clear();
                foreach (var item in items)
                {
                    Plants.Add(item);
                }
            }
            catch { /* Тут можна додати обробку помилок */ }
        }

        // Метод збереження
        public async Task SaveNewPlant()
        {
            if (string.IsNullOrEmpty(NewSpecies)) return;

            var plant = new Plant
            {
                Species = NewSpecies,
                WaterNeeds = NewWaterNeeds,
                GrowingConditions = "Кімнатні", // Можна додати поля в UI пізніше
                FloweringPeriod = "Весна",
                FertilizerNeeds = "Раз на місяць"
            };

            await _restService.CreatePlantAsync(plant);
            await ReloadPlants(); // Оновлюємо список після додавання
            ClearInputs();
        }

        public void ClearInputs()
        {
            NewSpecies = string.Empty;
            NewWaterNeeds = string.Empty;
        }
    }
}