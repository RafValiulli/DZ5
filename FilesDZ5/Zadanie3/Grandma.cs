using System.Collections.Generic;
using System.Linq;

namespace FilesDZ5.Zadanie3
{
    public class Grandma
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public List<string> Diseases { get; set; } = new List<string>();
        public List<string> Medicines { get; set; } = new List<string>();

        public override string ToString()
        {
            string diseaseStr = Diseases.Any() ? string.Join(", ", Diseases) : "Нет";
            string medicineStr = Medicines.Any() ? string.Join(", ", Medicines) : "Нет";
            return $"Бабуля: {Name}, Возраст: {Age}, Болезни: [{diseaseStr}], Лекарства: [{medicineStr}]";
        }
    }

    // --- Класс для Задания 3: Больница ---
    public class Hospital
    {
        public string Name { get; set; }
        public List<string> TreatableDiseases { get; set; } = new List<string>();
        public int Capacity { get; set; }
        public Stack<Grandma> Patients { get; set; } = new Stack<Grandma>(); // Используем Stack для пациентов

        public int CurrentLoad => Patients.Count;
        public double FillPercentage => (double)CurrentLoad / Capacity * 100;
        public bool IsFull => CurrentLoad >= Capacity;

        public override string ToString()
        {
            string treatableDiseasesStr = TreatableDiseases.Any() ? string.Join(", ", TreatableDiseases) : "Нет";
            return $"Больница: {Name}, Вместимость: {Capacity}, Лечит: [{treatableDiseasesStr}]";
        }
    }
}
