using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using FilesDZ5.Zadanie2;
using FilesDZ5.Zadanie3;

namespace FilesDZ5
{
    //Методы
    public class Program
    {
        //Задание 2: Управление студентами
        private const string StudentsFileName = "students.txt";
        public static Dictionary<string, Student> LoadStudentsFromFile(string fileName)
        {
            Dictionary<string, Student> students = new Dictionary<string, Student>();
            if (File.Exists(fileName))
            {
                try
                {
                    var lines = File.ReadAllLines(fileName);
                    foreach (var line in lines)
                    {
                        var student = Student.FromString(line);
                        bool v = student != null;
                        if (v)
                        {
                            string key = $"{student.LastName} {student.FirstName}";
                            if (!students.ContainsKey(key))
                            {
                                students.Add(key, student);
                            }
                            else
                            {
                                Console.WriteLine($"Внимание: Обнаружен дубликат студента '{key}' при загрузке. Пропущен.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке студентов из файла: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Файл '{fileName}' не найден. Создан пустой список студентов.");
            }
            return students;
        }
        public static void SaveStudentsToFile(string fileName, Dictionary<string, Student> students)
        {
            try
            {
                var lines = students.Values.Select(s => s.ToFileString()).ToList();
                File.WriteAllLines(fileName, lines);
                Console.WriteLine("Данные студентов успешно сохранены.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении студентов в файл: {ex.Message}");
            }
        }
        public static void StudentMenu(Dictionary<string, Student> students)
        {
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ СТУДЕНТОВ ---");
                Console.WriteLine("a. Новый студент");
                Console.WriteLine("b. Удалить студента");
                Console.WriteLine("c. Сортировать (по баллам)");
                Console.WriteLine("d. Показать всех студентов");
                Console.WriteLine("e. Выйти из меню");
                Console.Write("Введите команду: ");
                string command = Console.ReadLine()?.ToLower().Trim();

                switch (command)
                {
                    case "a":
                    case "новый студент":
                        AddNewStudent(students);
                        SaveStudentsToFile(StudentsFileName, students);
                        break;
                    case "b":
                    case "удалить":
                        DeleteStudent(students);
                        SaveStudentsToFile(StudentsFileName, students);
                        break;
                    case "c":
                    case "сортировать":
                        SortAndDisplayStudents(students);
                        break;
                    case "d":
                    case "показать всех":
                        DisplayAllStudents(students);
                        break;
                    case "e":
                    case "выйти":
                        Console.WriteLine("Выход из меню студентов.");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Попробуйте еще раз.");
                        break;
                }
            }
        }
        public static void AddNewStudent(Dictionary<string, Student> students)
        {
            Console.WriteLine("\n--- Добавление нового студента ---");
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                Console.WriteLine("Фамилия и имя не могут быть пустыми.");
                return;
            }

            string key = $"{lastName} {firstName}";
            if (students.ContainsKey(key))
            {
                Console.WriteLine($"Студент с именем '{key}' уже существует.");
                return;
            }

            int birthYear;
            Console.Write("Введите год рождения: ");
            while (!int.TryParse(Console.ReadLine(), out birthYear) || birthYear < 1900 || birthYear > DateTime.Now.Year)
            {
                Console.Write("Некорректный год рождения. Введите число от 1900 до текущего года: ");
            }

            Console.Write("Введите тип экзамена: ");
            string examType = Console.ReadLine();

            int score;
            Console.Write("Введите баллы: ");
            while (!int.TryParse(Console.ReadLine(), out score) || score < 0 || score > 100)
            {
                Console.Write("Некорректные баллы. Введите число от 0 до 100: ");
            }

            Student newStudent = new Student
            {
                LastName = lastName,
                FirstName = firstName,
                BirthYear = birthYear,
                ExamType = examType,
                Score = score
            };

            students.Add(key, newStudent);
            Console.WriteLine($"Студент '{key}' успешно добавлен.");
        }
        public static void DeleteStudent(Dictionary<string, Student> students)
        {
            Console.WriteLine("\n--- Удаление студента ---");
            Console.Write("Введите фамилию студента для удаления: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите имя студента для удаления: ");
            string firstName = Console.ReadLine();

            string key = $"{lastName} {firstName}";
            if (students.Remove(key))
            {
                Console.WriteLine($"Студент '{key}' успешно удален.");
            }
            else
            {
                Console.WriteLine($"Студент '{key}' не найден.");
            }
        }
        public static void SortAndDisplayStudents(Dictionary<string, Student> students)
        {
            Console.WriteLine("\n--- Студенты, отсортированные по баллам (по возрастанию) ---");
            if (!students.Any())
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }

            var sortedStudents = students.Values.OrderBy(s => s.Score).ToList();
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student);
            }
        }
        public static void DisplayAllStudents(Dictionary<string, Student> students)
        {
            Console.WriteLine("\n--- Все студенты ---");
            if (!students.Any())
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }

            foreach (var student in students.Values)
            {
                Console.WriteLine(student);
            }
        }
        //Задание 3: Бабули и больницы
        public static void GrandmaHospitalSimulation()
        {
            // Инициализация больниц
            List<Hospital> hospitals = new List<Hospital>
            {
                new Hospital { Name = "Городская больница №1", Capacity = 3, TreatableDiseases = new List<string> { "Грипп", "Бронхит", "Гипертония", "Диабет" } },
                new Hospital { Name = "Частная клиника 'Здоровье'", Capacity = 2, TreatableDiseases = new List<string> { "Аллергия", "Мигрень", "Гастрит" } },
                new Hospital { Name = "Реабилитационный центр", Capacity = 4, TreatableDiseases = new List<string> { "Артрит", "Остеохондроз", "Подагра" } }
            };

            // Инициализация очереди бабуль
            Queue<Grandma> incomingGrandmas = new Queue<Grandma>();

            // Несколько предопределенных бабуль
            incomingGrandmas.Enqueue(new Grandma { Name = "Анна Ивановна", Age = 75, Diseases = { "Грипп", "Гипертония" }, Medicines = { "Парацетамол", "Энап" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Екатерина Петровна", Age = 80, Diseases = { "Артрит", "Остеохондроз", "Диабет" }, Medicines = { "Ибупрофен", "Глюкофаж" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Ольга Степановна", Age = 68, Diseases = { "Аллергия" }, Medicines = { "Супрастин" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Татьяна Николаевна", Age = 92, Diseases = { "Гастрит", "Мигрень", "Гипертония" }, Medicines = { "Омепразол", "Цитрамон", "Валидол" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Лидия Семеновна", Age = 70, Diseases = { "Бронхит" }, Medicines = { "Амброксол" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Надежда Федоровна", Age = 88, Diseases = { "Диабет", "Грипп", "Гипертония" }, Medicines = { "Инсулин", "Энап", "Терафлю" } });
            incomingGrandmas.Enqueue(new Grandma { Name = "Вера Павловна", Age = 65, Diseases = { }, Medicines = { } }); // Бабуля без болезней
            incomingGrandmas.Enqueue(new Grandma { Name = "Софья Борисовна", Age = 78, Diseases = { "Рак", "СПИД" }, Medicines = { "Химиотерапия" } }); // Болезни, которые никто не лечит

            Console.WriteLine("--- Симуляция распределения бабуль по больницам ---");
           
            while (true)
            {
                DisplayHospitalStatus(hospitals);
                DisplayGrandmaQueueStatus(incomingGrandmas);

                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Принять следующую бабулю из очереди");
                Console.WriteLine("2. Добавить новую бабулю (ввод с клавиатуры)");
                Console.WriteLine("3. Выйти из симуляции");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (incomingGrandmas.Any())
                    {
                        Grandma currentGrandma = incomingGrandmas.Dequeue();
                        Console.WriteLine($"\nПрибыла бабуля: {currentGrandma.Name}");
                        DistributeGrandma(currentGrandma, hospitals, incomingGrandmas);
                    }
                    else
                    {
                        Console.WriteLine("Очередь бабуль пуста. Добавьте новых бабуль или выйдите.");
                    }
                }
                else if (choice == "2")
                {
                    Grandma newGrandma = CreateGrandmaFromInput();
                    if (newGrandma != null)
                    {
                        incomingGrandmas.Enqueue(newGrandma);
                        Console.WriteLine($"Бабуля {newGrandma.Name} добавлена в очередь.");
                    }
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Выход из симуляции.");
                    break;
                }
                else
                {
                    Console.WriteLine("Некорректный выбор. Пожалуйста, введите 1, 2 или 3.");
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
        public static Grandma CreateGrandmaFromInput()
        {
            Console.WriteLine("\n--- Ввод информации о новой бабуле ---");
            Console.Write("Имя бабули: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return null;
            }

            int age;
            Console.Write("Возраст бабули: ");
            while (!int.TryParse(Console.ReadLine(), out age) || age <= 0 || age > 120)
            {
                Console.Write("Некорректный возраст. Введите число от 1 до 120: ");
            }

            Console.Write("Болезни (через запятую, например: Грипп,Гипертония): ");
            List<string> diseases = Console.ReadLine()
                                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(d => d.Trim())
                                    .Where(d => !string.IsNullOrWhiteSpace(d))
                                    .ToList();

            Console.Write("Лекарства (через запятую, например: Парацетамол,Энап): ");
            List<string> medicines = Console.ReadLine()
                                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(m => m.Trim())
                                    .Where(m => !string.IsNullOrWhiteSpace(m))
                                    .ToList();

            return new Grandma { Name = name, Age = age, Diseases = diseases, Medicines = medicines };
        }
        public static void DisplayHospitalStatus(List<Hospital> hospitals)
        {
            Console.WriteLine("\n--- Статус больниц ---");
            foreach (var hospital in hospitals)
            {
                Console.WriteLine($"- {hospital.Name}");
                Console.WriteLine($"  Лечит болезни: {string.Join(", ", hospital.TreatableDiseases)}");
                Console.WriteLine($"  Пациентов: {hospital.CurrentLoad} из {hospital.Capacity} ({hospital.FillPercentage:F2}%)");
                Console.Write("  Текущие пациенты: ");
                if (hospital.Patients.Any())
                {
                    Console.WriteLine(string.Join(", ", hospital.Patients.Select(p => p.Name)));
                }
                else
                {
                    Console.WriteLine("Нет");
                }
            }
        }
        public static void DisplayGrandmaQueueStatus(Queue<Grandma> incomingGrandmas)
        {
            Console.WriteLine("\n--- Очередь бабуль ---");
            if (incomingGrandmas.Any())
            {
                int count = 1;
                foreach (var grandma in incomingGrandmas)
                {
                    Console.WriteLine($"  {count++}. {grandma.Name} (Возраст: {grandma.Age}, Болезни: {string.Join(", ", grandma.Diseases)})");
                }
            }
            else
            {
                Console.WriteLine("Очередь пуста.");
            }
        }
        public static void DistributeGrandma(Grandma grandma, List<Hospital> hospitals, Queue<Grandma> remainingGrandmas)
        {
            Hospital assignedHospital = null;

            if (!grandma.Diseases.Any())
            {
                // Бабуля без болезней хочет попасть в первую свободную клинику
                assignedHospital = hospitals.FirstOrDefault(h => !h.IsFull);
                if (assignedHospital != null)
                {
                    assignedHospital.Patients.Push(grandma);
                    Console.WriteLine($"{grandma.Name} (без болезней) направлена в {assignedHospital.Name} (как в первую свободную).");
                    return;
                }
            }
            else
            {
                // Бабуля с болезнями
                var suitableHospitals = new List<(Hospital hospital, double matchPercentage)>();

                foreach (var hospital in hospitals)
                {
                    if (!hospital.IsFull)
                    {
                        int treatedDiseaseCount = grandma.Diseases.Intersect(hospital.TreatableDiseases, StringComparer.OrdinalIgnoreCase).Count();
                        double matchPercentage = (double)treatedDiseaseCount / grandma.Diseases.Count * 100;

                        if (matchPercentage > 50) // Более 50% болезней лечатся
                        {
                            suitableHospitals.Add((hospital, matchPercentage));
                        }
                    }
                }

                // Выбираем больницу, которая лечит наибольший процент болезней
                assignedHospital = suitableHospitals
                                    .OrderByDescending(x => x.matchPercentage)
                                    .Select(x => x.hospital)
                                    .FirstOrDefault();

                if (assignedHospital != null)
                {
                    assignedHospital.Patients.Push(grandma);
                    Console.WriteLine($"{grandma.Name} направлена в {assignedHospital.Name} (лечит {suitableHospitals.First(x => x.hospital == assignedHospital).matchPercentage:F2}% ее болезней).");
                    return;
                }
            }

            // Если бабуля не попала ни в одну больницу
            Console.WriteLine($"К сожалению, {grandma.Name} остаётся на улице плакать, так как ей не нашлось подходящей или свободной больницы.");
        }


        // --- Задание 4: Обход графа в ширину для поиска кратчайшего пути
        public static List<string> FindShortestPathBFS(Dictionary<string, List<string>> graph, string startNode, string endNode)
        {
            if (!graph.ContainsKey(startNode) || !graph.ContainsKey(endNode))
            {
                Console.WriteLine("Начальный или конечный узел не найден в графе.");
                return null;
            }
            if (startNode == endNode)
            {
                return new List<string> { startNode };
            }

            Queue<string> queue = new Queue<string>();
            HashSet<string> visited = new HashSet<string>();
            Dictionary<string, string> parent = new Dictionary<string, string>(); // Для восстановления пути

            queue.Enqueue(startNode);
            visited.Add(startNode);
            parent[startNode] = null; // У стартового узла нет родителя

            while (queue.Any())
            {
                string currentNode = queue.Dequeue();

                if (currentNode == endNode)
                {
                    // Путь найден, восстанавливаем его
                    return ReconstructPath(parent, startNode, endNode);
                }

                if (graph.ContainsKey(currentNode))
                {
                    foreach (string neighbor in graph[currentNode])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            parent[neighbor] = currentNode; // Запоминаем родителя для восстановления пути
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }
            return null;
        }
        private static List<string> ReconstructPath(Dictionary<string, string> parent, string startNode, string endNode)
        {
            List<string> path = new List<string>();
            string current = endNode;
            while (current != null)
            {
                path.Add(current);
                if (parent.ContainsKey(current))
                {
                    current = parent[current];
                }
                else
                {
                    if (current != startNode)
                    {
                        Console.WriteLine($"Ошибка при восстановлении пути: у узла '{current}' нет родителя, но это не стартовый узел.");
                        return null;
                    }
                    current = null;
                }
            }
            path.Reverse();
            return path;
        }
        public static Dictionary<string, List<string>> CreateSampleGraph()
        {
            var graph = new Dictionary<string, List<string>>
            {
                { "A", new List<string> { "B", "C" } },
                { "B", new List<string> { "A", "D", "E" } },
                { "C", new List<string> { "A", "F" } },
                { "D", new List<string> { "B", "G" } },
                { "E", new List<string> { "B", "H" } },
                { "F", new List<string> { "C", "I" } },
                { "G", new List<string> { "D" } },
                { "H", new List<string> { "E" } },
                { "I", new List<string> { "F", "J" } },
                { "J", new List<string> { "I" } }
            };

            return graph;
        }

        //ТЕСТИРОВАНИЕ ЗАДАНИЙ
        public static void Main(string[] args)
        {
            // Тестирование Задание 2
            Console.WriteLine("Задание 2: Управление студентами");
            // Инициализация файла students.txt, если он не существует или пуст
            if (!File.Exists(StudentsFileName) || new FileInfo(StudentsFileName).Length == 0)
            {
                Dictionary<string, Student> initialStudents = new Dictionary<string, Student>
                {
                    { "Иванов Иван", new Student { LastName = "Иванов", FirstName = "Иван", BirthYear = 2000, ExamType = "Математика", Score = 85 } },
                    { "Петров Петр", new Student { LastName = "Петров", FirstName = "Петр", BirthYear = 2001, ExamType = "Физика", Score = 72 } },
                    { "Сидорова Анна", new Student { LastName = "Сидорова", FirstName = "Анна", BirthYear = 2000, ExamType = "Русский язык", Score = 91 } }
                };
                SaveStudentsToFile(StudentsFileName, initialStudents);
                Console.WriteLine("Создан файл 'students.txt' с начальными данными.");
            }

            Dictionary<string, Student> students = LoadStudentsFromFile(StudentsFileName);
            StudentMenu(students);

            // --- Тестирование Задания 3 ---
            Console.WriteLine("Задание 3: Бабули и больницы");
            GrandmaHospitalSimulation();

            // --- Тестирование Задания 4 ---
            Console.WriteLine("Задание 4: Обход графа");
            Dictionary<string, List<string>> graph = CreateSampleGraph();

            foreach (var node in graph)
            {
                Console.WriteLine($"  {node.Key}: {string.Join(", ", node.Value)}");
            }

            // Тест 1: Существующий путь
            string startNode1 = "A";
            string endNode1 = "G";
            List<string> path1 = FindShortestPathBFS(graph, startNode1, endNode1);
            Console.WriteLine($"\nКратчайший путь из {startNode1} в {endNode1}: {(path1 != null ? string.Join(" -> ", path1) : "Путь не найден")}");
            // Ожидаемый: A -> B -> D -> G

            // Тест 2: Путь к себе
            string startNode2 = "C";
            string endNode2 = "C";
            List<string> path2 = FindShortestPathBFS(graph, startNode2, endNode2);
            Console.WriteLine($"Кратчайший путь из {startNode2} в {endNode2}: {(path2 != null ? string.Join(" -> ", path2) : "Путь не найден")}");
            // Ожидаемый: C

            // Тест 3: Несуществующий путь
            string startNode3 = "A";
            string endNode3 = "X"; // Узел X не существует
            List<string> path3 = FindShortestPathBFS(graph, startNode3, endNode3);
            Console.WriteLine($"Кратчайший путь из {startNode3} в {endNode3}: {(path3 != null ? string.Join(" -> ", path3) : "Путь не найден")}");
            // Ожидаемый: Путь не найден (т.к. X нет в графе)

            // Тест 4: Путь между изолированными частями (если возможно)
            string startNode4 = "A";
            string endNode4 = "J";
            List<string> path4 = FindShortestPathBFS(graph, startNode4, endNode4);
            Console.WriteLine($"Кратчайший путь из {startNode4} в {endNode4}: {(path4 != null ? string.Join(" -> ", path4) : "Путь не найден")}");
            // Ожидаемый: A -> C -> F -> I -> J

            Console.ReadKey();
        }
    }
}