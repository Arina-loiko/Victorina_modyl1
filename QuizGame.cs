using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Викторина_модульная1
{
    internal class QuizGame
    {
        private List<Question> easyQuestions;
        private List<Question> mediumQuestions;
        private List<Question> hardQuestions;
        private List<Question> masterQuestions;

        public QuizGame()
        {
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            easyQuestions = new List<Question>
            {
                new Question("Сколько будет 2 + 2?", new List<string> {"3", "4", "5", "6"}, 2),
                new Question("Какая страна самая большая?", new List<string> {"Беларусь", "Ватикан", "Россия", "Америка"}, 3),
                new Question("Сколько месяцев в году?", new List<string> {"10", "11", "12", "13"}, 3),
                new Question("Кого называют «царём зверей»?", new List<string> {"Лев", "Корова", "Динозавр", "Петух"}, 1),
                new Question("Сколько дней в неделе?", new List<string> {"5", "6", "8", "7"}, 4),
                new Question("Какое время года следует за зимой?", new List<string> {"Лето", "Весна", "Осень", "Зима"}, 2),
                new Question("Сколько будет 5 * 6?", new List<string> {"25", "30", "35", "40"}, 2),
                new Question("Как называется наша планета?", new List<string> {"Марс", "Венера", "Земля", "Юпитер"}, 3),
                new Question("Сколько пальцев на одной руке?", new List<string> {"5", "2", "6", "7"}, 1),
                new Question("Какое животное дает молоко?", new List<string> {"Курица", "Осел", "Свинья", "Корова"}, 4),
                new Question("Сколько часов в сутках?", new List<string> {"12", "24", "36", "48"}, 2),
                new Question("За какой нотой идёт «ми»?", new List<string> {"до", "ре", "фа", "ля"}, 2),
                new Question("Какой месяц в году самый короткий?", new List<string> {"Сентябрь", "Март", "Февраль", "Август"}, 3),
                new Question("Какая птица откладывает самые большие яйца?", new List<string> {"Страус", "Утка", "Курица", "Голубь"}, 1),
                new Question("Сколько сторон у квадрата?", new List<string> {"3", "4", "5", "6"}, 2),
                new Question("Какая планета самая горячая?", new List<string> {"Юпитер", "Сатурн", "Земля", "Венера"}, 4),
                new Question("Как называется детеныш собаки?", new List<string> {"Котенок", "Щенок", "Теленок", "Поросенок"}, 2),
                new Question("Сколько сторон света есть?", new List<string> {"2", "3", "4", "5"}, 3),
                new Question("На каком материке мы живем?", new List<string> {"Евразия", "Африка", "Антарктида", "Австралия"}, 1),
                new Question("Сколько букв в русском алфавите?", new List<string> {"30", "31", "32", "33"}, 4)
            };


            mediumQuestions = new List<Question>
            {
                new Question("Сколько будет 15 * 7?", new List<string> {"95", "100", "105", "110"}, 3),
                new Question("Столица Франции?", new List<string> {"Лондон", "Берлин", "Москва", "Париж"}, 4),
                new Question("Сколько градусов в прямом угле?", new List<string> {"45", "90", "180", "360"}, 2),
                new Question("Какая планета известна как 'Красная планета'?", new List<string> {"Венера", "Марс", "Юпитер", "Сатурн"}, 2),
                new Question("Кто написал 'Евгения Онегина'?", new List<string> {"Толстой", "Достоевский", "Пушкин", "Чехов"}, 3),
                new Question("Сколько континентов на Земле?", new List<string> {"7", "6", "9", "8"}, 1),
                new Question("Какая самая длинная река в мире?", new List<string> {"Амазонка", "Нил", "Янцзы", "Миссисипи"}, 1),
                new Question("Сколько квадратов на шахматной доске?", new List<string> {"70", "58", "27", "64"}, 4),
                new Question("Какой газ преобладает в атмосфере Земли?", new List<string> {"Кислород", "Азот", "Углекислый газ", "Водород"}, 2),
                new Question("Сколько костей в теле взрослого человека?", new List<string> {"196", "206", "216", "226"}, 2),
                new Question("Сколько музыкантов в квинтете?", new List<string> {"4", "6", "3", "5"}, 4),
                new Question("Сколько глаз у мухи?", new List<string> {"10", "7", "5", "2"}, 3),
                new Question("Кто открыл Америку?", new List<string> {"Колумб", "Владимир Владимирович Путин", "Васко да Гама", "Кук"}, 1),
                new Question("Какая самая высокая гора в мире?", new List<string> {"Килиманджаро", "Эверест", "Монблан", "Эльбрус"}, 2),
                new Question("Сколько планет в Солнечной системе?", new List<string> {"7", "10", "9", "8"}, 4),
                new Question("В каком году впервые прошел кислотный дождь?", new List<string> {"1873", "1635", "1852", "1945"}, 3),
                new Question("Сколько лет длилась Столетняя война?", new List<string> {"116", "100", "99", "105"}, 1),
                new Question("Сколько основных органов чувств у человека?", new List<string> {"10", "3", "5", "6"}, 3),
                new Question("Кто написал 'Гамлета'?", new List<string> {"Диккенс", "Шекспир", "Гёте", "Байрон"}, 2),
                new Question("Сколько будет 25% от 200?", new List<string> {"25", "100", "75", "50"}, 4)
            };


            hardQuestions = new List<Question>
            {
                new Question("Чему равен интеграл от x^2 dx?", new List<string> {"x^3/2", "x^3/3", "2x^3", "3x^2"}, 2),
                new Question("Какое событие произошло позже всех?", new List<string> { "Принятие христианства на Руси", "Начало правления династии Романовых", "Медный бунт в Москве", "Введение опричнины Иваном Грозным"}, 2),
                new Question("Сколько элементов в периодической таблице Менделеева?", new List<string> {"108", "143", "128", "118"}, 4),
                new Question("Кто является автором классической геометрии, изложенной в труде «Начала»?", new List<string> { "Пифагор", "Архимед", "Евклид", "Ньютон"}, 3),
                new Question("Чему равно число пи с точностью до четырех знаков?", new List<string> { "3.1415", "3.1213", "3.1620", "3.1420"}, 1),
                new Question("Кто открыл закон всемирного тяготения?", new List<string> {"Эйнштейн", "Ньютон", "Галилей", "Кеплер"}, 2),
                new Question("Какой орган человеческого тела производит инсулин?", new List<string> {"Печень", "Почки", "Поджелудочная железа", "Селезенка"}, 3),
                new Question("Сколько хромосом у здорового человека?", new List<string> { "46", "44", "48", "50"}, 1),
                new Question("Какое полезное ископаемое является основным в составе кимберлитовой трубки?", new List<string> { "Золото", "Каменный уголь", "Нефть", "Алмазы"}, 4),
                new Question("Кто написал 'Фауста'?", new List<string> {"Шиллер", "Гёте", "Гейне", "Лessing"}, 2),
                new Question("Какой химический элемент имеет атомный номер 79?", new List<string> {"Ртуть", "Серебро", "Золото", "Платина"}, 3),
                new Question("Сколько спутников у Юпитера?", new List<string> {"12", "24", "67", "95"}, 4),
                new Question("Кто был первым президентом США?", new List<string> { "Вашингтон", "Джефферсон", "Линкольн", "Рузвельт"}, 1),
                new Question("Кто из поэтов является одним из основоположников русского романтизма и автором элегии «Море»?", new List<string> { "А.С. Пушкин", "В.А. Жуковский", "М.Ю. Лермонтов", "Ф.И. Тютчев"}, 2),
                new Question("Чему равна производная от е^x?", new List<string> {"0", "1", "e^x", "x*e^x"}, 3),
                new Question("Кто написал 'Так говорил Заратустра'?", new List<string> {"Кант", "Шопенгауэр", "Ницше", "Гегель"}, 3),
                new Question("Какой газ используют растения для фотосинтеза?", new List<string> { "Углекислый газ", "Азот", "Кислород", "Водород"}, 1),
                new Question("Сколько лет правил Петр 1?", new List<string> {"25", "36", "49", "42"}, 4),
                new Question("Какая самая твердая субстанция в человеческом теле?", new List<string> {"Кость", "Зубная эмаль", "Ноготь", "Волос"}, 2),
                new Question("Кто разработал теорию относительности?", new List<string> { "Эйнштейн", "Ньютон", "Бор", "Планк"}, 1)
            };
            masterQuestions = new List<Question>
            {
                new Question("Решите дифференциальное уравнение: y'' + y = 0", new List<string> {"y = e^x", "y = sin(x) + cos(x)", "y = x^2", "y = ln(x)"}, 2),
                new Question("Кто доказал Великую теорему Ферма?", new List<string> {"Эйнштейн", "Перельман", "Уайлс", "Хокинг"}, 3),
                new Question("Сколько измерений в теории струн?", new List<string> {"4", "10", "11", "26"}, 3),
                new Question("Кто сформулировал принцип неопределенности?", new List<string> {"Бор", "Дирак", "Шрёдингер", "Гейзенберг"}, 4),
                new Question("Кто доказал теорему о неполноте?", new List<string> {"Тьюринг", "Гёдель", "Кантор", "Гильберт"}, 2),
                new Question("Какой математик решил проблему базиса?", new List<string> {"Гротендик", "Перельман", "Уайлс", "Тейт"}, 1),
                new Question("Какая частица была открыта на БАК в 2012 году?", new List<string> {"Тау-нейтрино", "Топ-кварк", "Бозон Хиггса", "Гравитон"}, 3),
                new Question("Кто разработал QCD (квантовую хромодинамику)?", new List<string> { "Гелл-Манн", "Фейнман", "Вайнберг", "Гросс"}, 1),
                new Question("Какое уравнение описывает черные дыры?", new List<string> {"Уравнение Дирака", "Уравнение Эйнштейна", "Уравнение Шрёдингера", "Уравнение Навье-Стокса"}, 2),
                new Question("Кто решил проблему Пуанкаре?", new List<string> {"Уайлс", "Перельман", "Серр", "Тьюринг"}, 2),
                new Question("Сколько лет заняло доказательство теоремы Ферма?", new List<string> {"100", "258", "358", "458"}, 3),
                new Question("Кто создал теорию катастроф?", new List<string> { "Пуанкаре", "Арнольд", "Смейл", "Том"}, 4),
                new Question("«Первый человек спустился на землю с неба», – гласит легенда африканского народа суахили. А кто ему в этом помог?", new List<string> {"Слон", "Обезьяна", "Лев", "Жираф" }, 4),
                new Question("Какая проблема была седьмой в списке Гильберта?", new List<string> {"Континуум-гипотеза", "Проблема Римана", "Трансцендентность чисел", "Проблема Гольдбаха"}, 3),
                new Question("Какая из этих теорем была доказана российским математиком Григорием Перельманом?", new List<string> { "Великая теорема Ферма", "Теорема Пифагора", "Гипотеза Пуанкаре", "Теорема о конечных группах"}, 3),
                new Question("Чему равна постоянная Планка (в Дж с) с точностью до 10^-3 4?", new List<string> {"6.626", "5.391", "7.248", "8.314"}, 1),
                new Question("Какое число является решением уравнения Римана-Гурвица?", new List<string> {"1", "0", "число пи", "e"}, 2),
                new Question("Какое число называется 'постоянная тонкой структуры'?", new List<string> { "корень двух", "число пи", "e", "1/137"}, 4),
                new Question("Сколько групп в классификации конечных простых групп?", new List<string> {"18", "26", "32", "48"}, 1),
                new Question("Какая константа появляется в распределении простых чисел?", new List<string> {"число пи", "e", "у (постоянная Эйлера)", "C (постоянная Бруна)"}, 3),
            };
        }
        private List<Question> GetQuestions(string level)
        {
            if (level == "easy") return easyQuestions;
            else if (level == "medium") return mediumQuestions;
            else if (level == "hard") return hardQuestions;
            else if (level == "master") return masterQuestions;
            else return new List<Question>();
        }
        public void StartGame()
        {
            bool playAgain = true;
            while (playAgain)
            {
                Console.WriteLine("=== ВИКТОРИНА ===");
                Console.WriteLine("Выберите уровень сложности:");
                Console.WriteLine("1. Легкий");
                Console.WriteLine("2. Средний");
                Console.WriteLine("3. Сложный");
                Console.WriteLine("4. Мастер");
                Console.Write("Ваш выбор (1-4): ");
                string[] lvl = { "easy", "medium", "hard", "master" };
                string[] lvlName = { "Легкий", "Средний", "Сложный", "Мастер" };
                int ch;
                while (!int.TryParse(Console.ReadLine(), out ch) || ch < 1 || ch > 4)
                {
                    Console.Write("ВВЕДИТЕ ОТ 1!!! ДО 4!!!: ");
                }
                string selectLvl = lvl[ch - 1];
                Console.WriteLine($"\nВыбран уровень: {lvlName[ch - 1]}");
                Console.WriteLine($"Количество вопросов: 20");
                Console.WriteLine("Удачных вам голодных игр!\n");
                PlayLevel(selectLvl);
                Console.WriteLine("\nХотите сыграть еще раз?");
                Console.WriteLine("1. Да, мне очень понравилось, автор просто гений");
                Console.WriteLine("2. Нет, выйти из игры");
                Console.Write("Ваш выбор(1-2): ");
                int restartChoice;
                while (!int.TryParse(Console.ReadLine(), out restartChoice) || restartChoice < 1 || restartChoice > 2)
                {
                    Console.Write("(Если вы не можете даже нажать нужную цифру то лучше не играйте в это) Попробуйте еще раз ввести правильную цифру: ");
                }
                playAgain = (restartChoice == 1);
            }
            Console.WriteLine("\nСпасибо за игру! С вас пять тысяч:)!");
        } 
        private void PlayLevel(string level)
        {
            var questions = GetQuestions(level);
            int score = 0;
            int questionNumber = 1;
            foreach (var question in questions)
            {
                Console.WriteLine($"=== Вопрос {questionNumber} из 20 ===");
                question.DisplayQuestion();
                Console.Write("Ваш ответ: ");
                int answer;
                while (!int.TryParse(Console.ReadLine(), out answer) || answer < 1 || answer > 4)
                {
                    Console.Write($"читайте пожалуйства внимательно, всего на выбор 4 варианта, выберите из этого перечня, БУДЬТЕ ТАК ЛЮБЕЗНЫ:)  ");
                }
                questionNumber++;
            }
            ShowResults(score, questions.Count);
        }
        private void ShowResults(int score, int totalQuestions)
        {
            Console.WriteLine("=== РЕЗУЛЬТАТЫ ===");
            Console.WriteLine($"Правильных ответов: {score} из {totalQuestions}");
            if (score >= 18)
                Console.WriteLine("Гениально!! Вы очень умны(попробуйте решить без интернета)");
            else if (score >= 15)
                Console.WriteLine("Очень хорошо! Но я уверенна вы могли лучше");
            else if (score >= 12)
                Console.WriteLine("Неплохо, но почитайте книги");
            else if (score >= 8)
                Console.WriteLine("Фу, ужас такое не знать");
            else
                Console.WriteLine("Иди учись!! Такую базу не знать, позор");
        }
    }
}
