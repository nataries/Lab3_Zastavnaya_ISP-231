
//for(int i = 0, j = 0 ; i<10; i++, j++)
//{
//    Console.WriteLine($"{i+j}");
//}

//int sum = 0;
//for (int i = 1; i <=10; i++)
//{
//    sum += i;
//}
//Console.WriteLine($"{sum}");

//int k = 10;
//do
//{
//    Console.WriteLine(k);
//    k--;
//}
//while (k > 0);

//string text = "Hello world";
//foreach(char sym in text)
//{
//    Console.WriteLine(sym);
//}

//for(int i = 1; i < 10;i++)
//{
//    for(int j = 1; j < 10; j++)
//    {
//        Console.Write($"{i * j}\t");
//    }
//    Console.WriteLine();
//}

//Console.WriteLine("Добро пожаловать в Эхо-чат! Напиши что-нибудь (или 'выход' для завершения): ");
//while (true)
//{
//    string input = Console.ReadLine();
//    if (input == null)
//    {
//        continue;
//    }
//    if (input.ToLower() == "выход")
//    {
//        Console.WriteLine("До встречи");
//        break;
//    }
//    Console.WriteLine(input);
//}


//DayOfWeek day = DayOfWeek.Понедельник;
//Console.WriteLine(day);
//enum DayOfWeek { Понедельник, Вторник, Среда, Четверг, Пятница, Суббота, Воскресенье  }


//TaskPriority priority = TaskPriority.High;
//Console.WriteLine((int)priority);
//enum TaskPriority { Low = 1, Medium = 2, High = 3}

//DayOfWeek day = DayOfWeek.Суббота;
//switch (day)
//{
//    case DayOfWeek.Суббота:
//    case DayOfWeek.Воскресенье:
//        Console.WriteLine("Выходной"); break;
//    default:
//        Console.WriteLine("Будний день!"); break;
//}
//enum DayOfWeek { Понедельник = 1, Вторник = 2, Среда = 3, Четверг = 4, Пятница = 5, Суббота = 6, Воскресенье = 7 }


//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));
//for (int i = 0; i < times.Length; i++)
//{
//    TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine($"\nВремя сейчас: {time}");

//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.Write($"{h} - ");
//        switch(time)
//        {
//            case TimeOfDay.Утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку с мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадётся по базару",
//                    _ => "ничего не делает"
//                });break;
//            case TimeOfDay.День:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "тренируется на арене",
//                    Hero.маг => "изучает древние книги",
//                    Hero.вор => "прячется в тенях",
//                    _ => ""
//                }); break;
//            case TimeOfDay.Вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо у костра",
//                    Hero.маг => "создаёт магический щит",
//                    Hero.вор => "планирует налёт",
//                    _ => ""
//                }); break;
//            case TimeOfDay.Ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит в палатке",
//                    Hero.маг => "медитирует под луной",
//                    Hero.вор => "лезет в чужой дом",
//                    _ => ""
//                }); break;
//        }
//    }
//}
//enum Hero {воин, маг, вор }
//enum TimeOfDay {Утро, День, Вечер, Ночь }

