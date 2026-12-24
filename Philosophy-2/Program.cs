namespace Philosophy_2
{
    internal class Program
    {
        abstract class Concept
        {
            public string Name { get; set; }
            public Concept(string name) => Name = name;
            public abstract void Describe();
        }

        
        class RealistConcept : Concept
        {
            public static string UniversalProperty { get; set; } = "Разумность (универсалия)";
            public string IndividualData { get; set; }

            public RealistConcept(string name, string individualData) : base(name)
                => IndividualData = individualData;

            public override void Describe()
            {
                Console.WriteLine($"  [Реалист] {Name}: универсалия = «{UniversalProperty}», " +
                                  $"индивидуальное = «{IndividualData}»");
            }
        }

        
        class NominalistConcept : Concept
        {
            public string IndividualData { get; set; }

            public NominalistConcept(string name, string individualData) : base(name)
                => IndividualData = individualData;

            public override void Describe()
            {
                Console.WriteLine($"  [Номиналист] {Name}: «{IndividualData}» — " +
                                  $"общее здесь лишь имя, данное после вещей");
            }
        }


        enum CategoryLevel { Genus, Species, Individual }

        class MedievalCategory
        {
            public string Name { get; }
            public CategoryLevel Level { get; }
            public MedievalCategory Parent { get; set; }

            public MedievalCategory(string name, CategoryLevel level, MedievalCategory parent = null)
            {
                Name = name;
                Level = level;
                Parent = parent;
            }

            public bool IsValidHierarchy()
            {
                switch (Level)
                {
                    case CategoryLevel.Genus:
                        return Parent == null;
                    case CategoryLevel.Species:
                        return Parent != null && Parent.Level == CategoryLevel.Genus;
                    case CategoryLevel.Individual:
                        return Parent != null && Parent.Level == CategoryLevel.Species;
                    default:
                        return false;
                }
            }

            public override string ToString() => $"{Level} «{Name}»";
        }

        

        enum ArgumentStatus { Unproven, PartiallyProven, Proven }

        class ArgumentStep
        {
            public int Id { get; }
            public string Description { get; }
            public List<int> Requires { get; }
            public ArgumentStatus Status { get; set; } = ArgumentStatus.Unproven;

            public ArgumentStep(int id, string description, IEnumerable<int> requires)
            {
                Id = id;
                Description = description;
                Requires = new List<int>(requires);
            }
        }

        class ArgumentChain
        {
            private readonly List<ArgumentStep> _steps = new List<ArgumentStep>();

            public void AddStep(int id, string description, IEnumerable<int> requires)
                => _steps.Add(new ArgumentStep(id, description, requires));

            public bool ProveStep(int id)
            {
                var step = _steps.FirstOrDefault(s => s.Id == id);
                if (step == null) return false;

                foreach (var req in step.Requires)
                {
                    var dep = _steps.FirstOrDefault(s => s.Id == req);
                    if (dep == null || dep.Status != ArgumentStatus.Proven)
                        return false;
                }

                step.Status = ArgumentStatus.Proven;
                return true;
            }

            public ArgumentStatus GetState()
            {
                if (_steps.Count == 0) return ArgumentStatus.Unproven;
                if (_steps.All(s => s.Status == ArgumentStatus.Proven)) return ArgumentStatus.Proven;
                if (_steps.Any(s => s.Status == ArgumentStatus.Proven)) return ArgumentStatus.PartiallyProven;
                return ArgumentStatus.Unproven;
            }

            public void PrintChain()
            {
                foreach (var s in _steps)
                    Console.WriteLine($"    Шаг {s.Id} [{s.Status}]: {s.Description}");
            }
        }

        

        enum TrustLevel { Scripture, ChurchFathers, Reason, Unverified }

        static class AuthorityValidator
        {
            public static bool ValidateStatement(string text, TrustLevel level)
            {
                switch (level)
                {
                    case TrustLevel.Scripture:
                    case TrustLevel.ChurchFathers:
                        return true;

                    case TrustLevel.Reason:
                        {
                            var lower = text.ToLowerInvariant();
                            bool hasLogic =
                                lower.Contains("следовательно") ||
                                lower.Contains("потому что") ||
                                (lower.Contains("если") && lower.Contains("то"));
                            return hasLogic;
                        }

                    case TrustLevel.Unverified:
                        throw new InvalidOperationException(
                            "Источник не авторитетен и не проверен разумом — утверждение отклонено");

                    default:
                        return false;
                }
            }
        }

      

        class PhilosophyApp
        {
            static void Main()
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Part1();
                Part2();
                Part3();
                Part4();
            }

            static void Part1()
            {
                Console.WriteLine("=== ЧАСТЬ 1. Универсалии: реализм vs номинализм ===\n");

                RealistConcept.UniversalProperty = "Разумность (общая универсалия)";

                var r1 = new RealistConcept("Сократ", "смертен, философ, учитель Платона");
                var r2 = new RealistConcept("Платон", "смертен, основатель Академии");
                var r3 = new RealistConcept("Аристотель", "смертен, основатель Ликея");

                var n1 = new NominalistConcept("«Сократ»", "имя для конкретного индивида");
                var n2 = new NominalistConcept("«Платон»", "имя для конкретного индивида");
                var n3 = new NominalistConcept("«Аристотель»", "имя для конкретного индивида");

                Console.WriteLine("Реалисты (общая универсалия + индивидуальные данные):");
                r1.Describe(); r2.Describe(); r3.Describe();

                Console.WriteLine("\nНоминалисты (только индивидуальные данные):");
                n1.Describe(); n2.Describe(); n3.Describe();

                Console.WriteLine("\nСравнение подходов:");
                ComparePhilosophicalApproach(r1, n1);
                ComparePhilosophicalApproach(r2, r3);
                ComparePhilosophicalApproach(n2, n3);
                Console.WriteLine();
            }

            static string Position(Concept c)
            {
                if (c is RealistConcept) return "РЕАЛИЗМ (универсалии существуют до вещей)";
                if (c is NominalistConcept) return "НОМИНАЛИЗМ (универсалии — имена после вещей)";
                return "неизвестная позиция";
            }

            static void ComparePhilosophicalApproach(Concept a, Concept b)
            {
                Console.WriteLine($"  {a.Name} → {Position(a)}");
                Console.WriteLine($"  {b.Name} → {Position(b)}");

                if (a is RealistConcept && b is RealistConcept)
                    Console.WriteLine("  Вывод: оба реалисты — общее есть реальная универсалия класса.\n");
                else if (a is NominalistConcept && b is NominalistConcept)
                    Console.WriteLine("  Вывод: оба номиналисты — общее существует только как имя.\n");
                else
                    Console.WriteLine("  Вывод: спор. Реалист считает общее реально существующим " +
                                      "(static-свойство класса), номиналист — лишь именем после вещей.\n");
            }

            static void Part2()
            {
                Console.WriteLine("=== ЧАСТЬ 2. Древо Порфирия: валидация иерархии ===\n");

                var substance = new MedievalCategory("Субстанция", CategoryLevel.Genus);
                var human = new MedievalCategory("Человек", CategoryLevel.Species, substance);
                var horse = new MedievalCategory("Конь", CategoryLevel.Species, substance);
                var socrates = new MedievalCategory("Сократ", CategoryLevel.Individual, human);
                var bucentaur = new MedievalCategory("Буцефал", CategoryLevel.Individual, horse);

                Console.WriteLine("Корректная иерархия:");
                foreach (var c in new[] { substance, human, horse, socrates, bucentaur })
                    Console.WriteLine($"  {c} → корректно: {c.IsValidHierarchy()}");

                Console.WriteLine("\nНевалидные примеры:");
                var orphanInd = new MedievalCategory("Платон", CategoryLevel.Individual, null);
                Console.WriteLine($"  {orphanInd} (индивид без вида) → корректно: {orphanInd.IsValidHierarchy()}");

                var wrongInd = new MedievalCategory("Аристотель", CategoryLevel.Individual, substance);
                Console.WriteLine($"  {wrongInd} (родитель — род, а не вид) → корректно: {wrongInd.IsValidHierarchy()}");

                var wrongSpec = new MedievalCategory("Растение", CategoryLevel.Species, socrates);
                Console.WriteLine($"  {wrongSpec} (вид под индивидом) → корректно: {wrongSpec.IsValidHierarchy()}");
                Console.WriteLine();
            }

            static void Part3()
            {
                Console.WriteLine("=== ЧАСТЬ 3. Путь от движения (Фома Аквинский) ===\n");

                var chain = new ArgumentChain();
                chain.AddStep(1, "В мире наблюдается движение (изменение).", Array.Empty<int>());
                chain.AddStep(2, "Всё движущееся приводится в движение чем-то иным.", new[] { 1 });
                chain.AddStep(3, "Бесконечная цепь причин движения невозможна (регресс в бесконечность).", new[] { 2 });
                chain.AddStep(4, "Следовательно, существует неподвижный Перводвигатель (Бог).", new[] { 3 });

                Console.WriteLine("Исходное состояние цепочки:");
                chain.PrintChain();

                Console.WriteLine("\nПопытка доказать шаг 4 до выполнения предпосылок:");
                Console.WriteLine($"  ProveStep(4) → {chain.ProveStep(4)}");
                Console.WriteLine($"  ProveStep(2) → {chain.ProveStep(2)}");
                Console.WriteLine($"  Состояние цепочки: {chain.GetState()}");

                Console.WriteLine("\nДоказываем шаги по порядку:");
                for (int i = 1; i <= 4; i++)
                    Console.WriteLine($"  ProveStep({i}) → {chain.ProveStep(i)}   " +
                                      $"(состояние: {chain.GetState()})");

                Console.WriteLine("\nИтоговое состояние цепочки:");
                chain.PrintChain();
                Console.WriteLine($"\n  Итог: {chain.GetState()}");
                Console.WriteLine();
            }

            static void Part4()
            {
                Console.WriteLine("=== ЧАСТЬ 4. Уровни доверия и обработка исключений ===\n");

                var examples = new (string text, TrustLevel level)[]
                {
                ("И сказал Бог: да будет свет", TrustLevel.Scripture),
                ("Августин учит о двух градах", TrustLevel.ChurchFathers),
                ("Если мир движется, то есть Перводвигатель", TrustLevel.Reason),
                ("Мир вечен, так считает один спорный автор", TrustLevel.Reason),
                ("Так учит один непроверенный автор", TrustLevel.Unverified)
                };

                foreach (var (text, level) in examples)
                {
                    try
                    {
                        bool ok = AuthorityValidator.ValidateStatement(text, level);
                        Console.WriteLine($"  [{level,-13}] «{text}»\n      → допустимо: {ok}");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"  [{level,-13}] «{text}»\n      → ОШИБКА: {ex.Message}");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
