using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Xml.Serialization;
using System.Data;
using System.Reflection;
namespace Program
{

    class Program
    {
        static List<Character> characters = new List<Character>();
        static int nextId = 1;
        static Character activeCharacter = null;
        static string filepath = "characters.json";


        static void Main(string[] args)
        {
            LoadCharacters();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== KARAKTER SİSTEMİ ===");
                Console.WriteLine("0-Çıkış");
                Console.WriteLine("1-Karakter Oluştur ");
                Console.WriteLine("2-Karakterleri Listele");
                Console.WriteLine("3-Karakter Sil");
                Console.WriteLine("4-Skill Ekle");
                Console.WriteLine("5-Skill Listele");
                Console.WriteLine("6-Karakter Seç");
                Console.WriteLine("7-Aktif Karakter Bilgisi");
                Console.WriteLine("8-XP Ekle");
                Console.WriteLine("9-Skill Upgrade");
                Console.WriteLine("10-Skill Sil");
                Console.WriteLine("11-Quest Al");
                Console.WriteLine("12-Quest Listele");
                Console.WriteLine("13-Quest Tamamla");
                Console.Write("Seçimin : ");
                string secim = Console.ReadLine() ?? "";

                if (secim == "0")
                {
                    break;
                }
                else if (secim == "1")
                {
                    CreateCharacter();
                }
                else if (secim == "2")
                {
                    ListCharacter();
                }
                else if (secim == "3")
                {
                    DeleteCharacter();
                }
                else if (secim == "4")
                {
                    AddSkill();
                }
                else if (secim == "5")
                {
                    ListSkills();
                }
                else if (secim == "6")
                {
                    SelectCharacter();
                }
                else if (secim == "7")
                {
                    ShowActiveCharacter();
                }
                else if (secim == "8")
                {
                    AddXpToActiveCharacter();
                }
                else if( secim == "9")
                {
                    UpgradeSkill();
                }
                else if(secim == "10")
                {
                    RemoveSkill();
                }
                else if (secim == "11")
                {
                    AddQuestToActive();
                }
                else if (secim == "12")
                {
                    ListQuest();
                }
                else if (secim == "13")
                {
                    CompleteQuest();
                }
                else
                {
                    Console.WriteLine("Yanlış Tuşlama");
                    Console.ReadLine();
                }
            }
        }

        static int ReadIntInRange(string prompt, int min, int max, bool allowZeroBack = false)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Geçerli bir sayı gir.");
                    Console.ReadKey();
                    continue;
                }

                if (allowZeroBack && value == 0)
                {
                    return 0; 
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Lütfen {min} ile {max} arasında bir sayı gir.");
                    Console.ReadKey();
                    continue;
                }
                return value;

            }
        }



        static void CreateCharacter()
        {
            while (true)
            {
                Console.Write("Karakter Adı : ");
                string name = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("İsim boş olamaz!");
                    continue;
                }

                int age = ReadIntInRange("Karakter Yaşı : ", 1, 120);

                while (true)
                {
                    Console.WriteLine("1-Savaşçı");
                    Console.WriteLine("2-Büyücü");
                    Console.WriteLine("3-Okçu");
                    int classChoice = ReadIntInRange("Sınıf Seç (1-3) : ", 1, 3);
                    int str = ReadIntInRange("Güç (1-10) : ", 1, 10);
                    int intel = ReadIntInRange("Zeka (1-10) : ", 1, 10);
                    int endu = ReadIntInRange("Dayanıklılık (1-10) : ", 1, 10);

                    string classType = "";
                    if (classChoice == 1) classType = "Savaşçı";
                    else if (classChoice == 2) classType = "Büyücü";
                    else if (classChoice == 3) classType = "Okçu";
                    else classType = "Bilinmiyor";


                    Character c = new Character();
                    c.Id = nextId++;
                    c.Name = name;
                    c.Age = age;
                    c.Strength = str;
                    c.Intelligence = intel;
                    c.Endurance = endu;
                    c.ClassType = classType;
                    c.Level = 1;
                    c.Xp = Random.Shared.Next(1,20);
                    characters.Add(c);
                    SaveCharacters();
                    Console.WriteLine("Karakter Oluşturuldu ! ");
                    Console.ReadKey();
                    return;
                }

            }
        }


        static void ListCharacter()
        {
            Console.Clear();
            Console.WriteLine("=== KAYITLI KARAKTERLER ===");
            if (characters.Count == 0)
            {
                Console.WriteLine("Hiç karakter Yok . ");
            }
            else
            {
                foreach (var c in characters)
                {
                    Console.WriteLine($"ID           : {c.Id}");
                    Console.WriteLine($"İsim         : {c.Name}");
                    Console.WriteLine($"Yaş          : {c.Age}");
                    Console.WriteLine($"Level        : {c.Level}");
                    Console.WriteLine($"Aktif Xp     : {c.Xp}");
                    Console.WriteLine($"Sınıf        : {c.ClassType}");
                    Console.WriteLine($"Güç          : {c.Strength}");
                    Console.WriteLine($"Zeka         : {c.Intelligence}");
                    Console.WriteLine($"Dayanıklılık : {c.Endurance}");
                    Console.WriteLine("========================");
                }
            }
            Console.ReadKey();

        }



        static void DeleteCharacter()
        {
            Console.Write("Silmek istediğin karakter ID'si : ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Geçerli bir sayı gir.");
                Console.ReadKey();
                return;
            }
            var character = characters.Find(c => c.Id == id);
            if (character == null)
            {
                Console.WriteLine("Bu ID'de karakater bulunamadı..");
                Console.ReadKey();
                return;
            }
            if (activeCharacter == character)
                activeCharacter = null;

            characters.Remove(character);
            SaveCharacters();
            Console.WriteLine("Karakter Silindi!");
            Console.ReadKey();
        }



        static void AddSkill()
        {
            while (true)
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin! (Menü 6)");
                    Console.ReadKey();
                    return;
                }
                Console.Write($"{activeCharacter.Name} karakterine eklenecek Skill Adı : ");
                string name = Console.ReadLine();

                Console.Write("Skill Gücü : ");
                if (!int.TryParse(Console.ReadLine(), out int power))
                {
                    Console.WriteLine("Geçerli bir sayı gir.");
                    Console.ReadKey();
                    continue;
                }

                Skill s = new Skill { SkillName = name, Power = power };
                activeCharacter.Skills.Add(s);

                SaveCharacters();

                Console.WriteLine("Skill Başarıyla Eklendi!");
                Console.ReadKey();
                return;
            }
        }



        static void ListSkills()
        {
            Console.Write("Skillerini görmek istediğin karakter ID : ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Geçerli bir sayı gir.");
                Console.ReadKey();
                return;
            }

            var character = characters.Find(c => c.Id == id);

            if (character == null)
            {
                Console.WriteLine("Karakter Bulunamadı!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine($"=== {character.Name} Skill Listesi ===");

            if (character.Skills.Count == 0)
            {
                Console.WriteLine("Bu karakterde skill yok.");
            }
            else
            {
                foreach (var s in character.Skills)
                {
                    Console.WriteLine($"Skill : {s.SkillName} - Güç : {s.Power}");
                }
            }
            Console.ReadKey();
        }


        static void SelectCharacter()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine(" === KARAKTER SEÇME ===");

                if (characters.Count == 0)
                {
                    Console.WriteLine("Hiç Karakter yok. Önce Karakter oluşturun.");
                    Console.ReadKey();
                    return;
                }
                foreach (var c in characters)
                {
                    Console.WriteLine($"ID: {c.Id} - {c.Name} ({c.ClassType})");
                }
                Console.Write("Seçmek istediğin karakter ID : ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Geçerli bir sayı gir.");
                    Console.ReadKey();
                    continue;
                }
                var selected = characters.Find(c => c.Id == id);

                if (selected == null)
                {
                    Console.WriteLine("Böyle bir ID yok.");
                    Console.ReadKey();
                    continue;
                }
                activeCharacter = selected;
                Console.WriteLine($"Aktif Karakterler: {activeCharacter.Name}");
                Console.ReadKey();
                return;
            }

        }


        static void ShowActiveCharacter()
        {
            Console.Clear();
            if (activeCharacter == null)
            {
                Console.WriteLine("henüz bir karakter seçilmedi(Önce bir karakter seçin");
                Console.ReadKey();
                return;
            }
            Console.WriteLine(" === AKTİF KARAKTER BİLGİLERİ === ");
            Console.WriteLine($"ID               : {activeCharacter.Id}");
            Console.WriteLine($"İsim             : {activeCharacter.Name}");
            Console.WriteLine($"Yaş              : {activeCharacter.Age}");
            Console.WriteLine($"Sınıf            : {activeCharacter.ClassType}");
            Console.WriteLine($"Level            : {activeCharacter.Level}");
            Console.WriteLine($"XP               : {activeCharacter.Xp}");
            Console.WriteLine($"Güç              : {activeCharacter.Strength}");
            Console.WriteLine($"Zeka             : {activeCharacter.Intelligence}");
            Console.WriteLine($"Dayanıklılık     : {activeCharacter.Endurance}");
            Console.WriteLine();
            Console.ReadKey();

        }

            static void AddXpToActiveCharacter()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin (Menü 6)");
                    Console.ReadKey();
                    return;
                }
                Console.Write("Kaç XP eklemek istiyorsun? : ");
                if (!int.TryParse(Console.ReadLine(), out int xp) || xp <= 0)
                {
                    Console.WriteLine("Geçerli bir sayı gir.");
                    Console.ReadKey();
                    return;
                }
                activeCharacter.Xp += xp;

                bool leveled = TryLevelUp(activeCharacter);
                SaveCharacters();
                Console.WriteLine(leveled
                    ? "XP EKLENDİ ve LEVEL ATLADIN"
                    : "XP EKLENDİ !");
                Console.ReadKey();
            }

       

            static bool TryLevelUp(Character c)
            {
                bool leveledUp = false;
                while (c.Xp >= RequiredXpForNextLevel(c.Level))
                {
                    c.Xp -= RequiredXpForNextLevel(c.Level);
                    c.Level++;
                    leveledUp = true;

                    ApplyLevelUpRewards(c);
                }
                return leveledUp;
            }
            static int RequiredXpForNextLevel(int currentLevel)
            {
                return 100 * currentLevel;
            }
            static void ApplyLevelUpRewards(Character c)
            {
                if (c.ClassType == "Savaşçı")
                {
                    c.Strength += 2;
                    c.Endurance += 1;
                }
                else if (c.ClassType == "Büyücü")
                {
                    c.Intelligence += 2;
                    c.Endurance += 1;
                }
                else if (c.ClassType == "Okçu")
                {
                    c.Strength += 1;
                    c.Intelligence += 1;
                    c.Endurance += 1;
                }
                else
                {
                    c.Strength += 1;
                    c.Intelligence += 1;
                    c.Endurance += 1;
                }
                if (c.Skills != null)
                {
                    foreach (var s in c.Skills)
                    {
                        s.Power += 1;
                    }
                }
                c.SkillPoints += 1;
            }


            static void SaveCharacters()
            {
                var json = JsonSerializer.Serialize(characters);
                File.WriteAllText(filepath, json);
            }



            static void LoadCharacters()
            {
                if (!File.Exists(filepath))
                {
                    characters = new List<Character>();
                    nextId = 1;
                    return;
                }

                var json = File.ReadAllText(filepath);

                characters = JsonSerializer.Deserialize<List<Character>>(json);

                if (characters == null)
                    characters = new List<Character>();

                
                foreach (var c in characters)
                {
                    if (c.Skills == null)
                        c.Skills = new List<Skill>();
                    if (c.Quests == null)
                        c.Quests = new List<Quest>();
                    if (c.Level <= 0)
                        c.Level = 1; 
                    if (c.Xp < 0)
                        c.Xp = 0;
                }

                
                if (characters.Count > 0)
                    nextId = characters.Max(x => x.Id) + 1;
                else
                    nextId = 1;
            }
            
            static void UpgradeSkill()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin(menü 6)");
                    Console.ReadKey();
                    return;
                }

                if(activeCharacter.Skills.Count == 0 )
                {
                    Console.WriteLine("Bu karakterde skill. Yok önce skill ekleyin");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"=== {activeCharacter.Name} Skill Upgrade ===");
                Console.WriteLine($"Mevcut SkillPoints: {activeCharacter.SkillPoints}");
                for (int i = 0; i < activeCharacter.Skills.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {activeCharacter.Skills[i].SkillName} - Güç: {activeCharacter.Skills[i].Power}");
                }   

                int choice = ReadIntInRange("Hangi skill'i geliştirmek istiyorsun? ", 1, activeCharacter.Skills.Count);
                
                int points = ReadIntInRange("Kaç puan harcamak istiyorsun? ", 1, activeCharacter.SkillPoints);

                if (points > activeCharacter.SkillPoints)
                {
                    Console.WriteLine($"Yeterli puan yok! Mevcut:{activeCharacter.SkillPoints}");
                    Console.ReadKey();
                    return; 
                }

                activeCharacter.Skills[choice - 1].Power += points;
                activeCharacter.SkillPoints -= points;
                
                SaveCharacters();

                Console.WriteLine($"{activeCharacter.Skills[choice - 1].SkillName} skill'i {points} puan geliştirildi");
                Console.WriteLine($"Yeni Güç: {activeCharacter.Skills[choice - 1].Power}");
                Console.WriteLine($"Kalan SkillPoints: {activeCharacter.SkillPoints}");
                Console.ReadKey();
                
            }

            static void RemoveSkill()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin (menü 6)");
                    Console.ReadKey();
                    return;
                }

                if (activeCharacter.Skills.Count == 0)
                {
                    Console.WriteLine("karakterde silinecek skill yok");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"=== {activeCharacter.Name} skill listesi ===");
                for (int i = 0; i < activeCharacter.Skills.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {activeCharacter.Skills[i].SkillName} - Güç: {activeCharacter.Skills[i].Power}");
                }

                int choice = ReadIntInRange("Hangi skill'i silmek istiyorsun? ", 1, activeCharacter.Skills.Count);

                string removedSkillName = activeCharacter.Skills[choice - 1].SkillName;
                activeCharacter.Skills.RemoveAt(choice - 1);

                SaveCharacters();
                Console.WriteLine($"{removedSkillName} skill'i silindi");
                Console.ReadKey();
            }

            static List<Quest>GetAvaibleQuest()
            {
                return new List<Quest>
                {
                    new Quest {Id = 1, Title = "Goblin Avı", Description = "5 Goblin Öldür", XpReward = 50, IsCompleted = false},
                    new Quest {Id = 2, Title = "Hazine Arayışı", Description = "Kayıp hazineyi bul", XpReward = 100, IsCompleted = false},
                    new Quest {Id = 3, Title = "Köy Koruma", Description = "Kahraman ol", XpReward = 75, IsCompleted = false}
                };
            }

            static void AddQuestToActive()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin (menü 6)");
                    Console.ReadKey();
                    return;
                }

                Console.Clear();
                Console.WriteLine("Varolan Questler");
                var avaibleQuest = GetAvaibleQuest();
                
                for (int i = 0; i < avaibleQuest.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {avaibleQuest[i].Title} - XP: {avaibleQuest[i].XpReward}");
                    Console.WriteLine($"Açıklama: {avaibleQuest[i].Description}");
                }

                int choice = ReadIntInRange("Hangi quest'i almak istiyorsun? ", 1, avaibleQuest.Count);
                
                var selectedQuset = avaibleQuest[choice -1];
                var newQuest = new Quest
                {
                    Id = activeCharacter.Quests.Count + 1,
                    Title = selectedQuset.Title,
                    Description = selectedQuset.Description,
                    XpReward = selectedQuset.XpReward,
                    IsCompleted = false
                };

                activeCharacter.Quests.Add(newQuest);
                SaveCharacters();

                Console.WriteLine($"{newQuest.Title} Quest başarılı bir şekilde eklendi");
                Console.ReadKey();
            }

            static void ListQuest()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce Bir karakter seçin (menü 6)");
                    Console.ReadKey();
                    return;
                }

                Console.Clear();
                Console.WriteLine($"{activeCharacter.Name} Quest Listesi");
                
                if (activeCharacter.Quests.Count == 0)
                {
                    Console.WriteLine("Alınmış bir Quest yok");
                    Console.ReadKey();
                    return;
                }

                for (int i = 0; i < activeCharacter.Quests.Count; i++)
                {
                    var quest = activeCharacter.Quests[i];
                    string status = quest.IsCompleted ? "[Tamamlandı]" : "[Devam ediyor]";
                    Console.WriteLine($"{quest.Id}. {quest.Title} {status}");
                    Console.WriteLine($"Açıklama: {quest.Description}");
                    Console.WriteLine($"XP Ödülü: {quest.XpReward}");
                    Console.WriteLine();
                }
                Console.ReadKey();
            }

            static void CompleteQuest()
            {
                if (activeCharacter == null)
                {
                    Console.WriteLine("Önce bir karakter seçmelisin (menü 6)");
                    Console.ReadKey();
                    return;
                }

                if (activeCharacter.Quests.Count == 0)
                {
                    Console.WriteLine("Seçili Quest Yok");
                    Console.ReadKey();
                    return;
                }

                Console.Clear();
                Console.WriteLine("Bitmesini İstediğiniz Questi Seçiniz");

                for (int i = 0; i < activeCharacter.Quests.Count; i++)
                {
                    var q = activeCharacter.Quests[i];
                    string status = q.IsCompleted ?"[Tamamlandı]" : "[Devam ediyo]";
                    Console.WriteLine($"{q.Id}.{q.Title} {status} - Xp: {q.XpReward}");
                }

                int questId = ReadIntInRange("Hangi quest'i tamamlamak istiyorsun? ", 1, activeCharacter.Quests.Count);

                
                var quest = activeCharacter.Quests.Find(q => q.Id == questId);
                
                if (quest == null)
                {
                    Console.WriteLine("Quest bulunamadı!");
                    Console.ReadKey();
                    return;
                }

                
                if (quest.IsCompleted)
                {
                    Console.WriteLine("Bu quest zaten tamamlanmış!");
                    Console.ReadKey();
                    return;
                }

                
                quest.IsCompleted = true;

                
                activeCharacter.Xp += quest.XpReward;
                bool leveled = TryLevelUp(activeCharacter);

                
                SaveCharacters();

                Console.WriteLine($"\n'{quest.Title}' tamamlandı!");
                Console.WriteLine($"+{quest.XpReward} XP kazandın!");
                
                if (leveled)
                {
                    Console.WriteLine($"TEBRİKLER! Level {activeCharacter.Level}'e yükseldin!");
                }
                
                Console.ReadKey();

            }

    }
}
