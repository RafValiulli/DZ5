namespace FilesDZ5.Zadanie2
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int BirthYear { get; set; }
        public string ExamType { get; set; }
        public int Score { get; set; }

        public override string ToString()
        {
            return $"Фамилия: {LastName}, Имя: {FirstName}, Год рождения: {BirthYear}, Экзамен: {ExamType}, Баллы: {Score}";
        }

        // Метод для создания студента из строки (для чтения из файла)
        public static Student FromString(string studentData)
        {
            var parts = studentData.Split(',');
            if (parts.Length == 5)
            {
                return new Student
                {
                    LastName = parts[0].Trim(),
                    FirstName = parts[1].Trim(),
                    BirthYear = int.Parse(parts[2].Trim()),
                    ExamType = parts[3].Trim(),
                    Score = int.Parse(parts[4].Trim())
                };
            }
            return null;
        }

        // Метод для преобразования студента в строку (для записи в файл)
        public string ToFileString()
        {
            return $"{LastName},{FirstName},{BirthYear},{ExamType},{Score}";
        }
    }
}
