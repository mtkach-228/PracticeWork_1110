using System;

namespace PracticeWork_10.Models
{
    public class Plant
    {
        public int Id { get; set; }
        public string Species { get; set; } // Вид
        public string GrowingConditions { get; set; } // Умови зростання
        public string FloweringPeriod { get; set; } // Період цвітіння
        public string WaterNeeds { get; set; } // Потреби у воді
        public string FertilizerNeeds { get; set; } // Потреби у добривах
    }
}