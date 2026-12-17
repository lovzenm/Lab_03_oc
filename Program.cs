// === Часть 1. Арифметика и составные операторы ===
Console.WriteLine("Банковский счёт");
double balance = 1000;
Console.WriteLine($"Начальный баланс: {balance}");
balance += 500; // пополнение
Console.WriteLine($"После пополнения на 500: {balance}");
balance -= 200; // покупка
Console.WriteLine($"После покупки на 200: {balance}");
balance *= 1.05; // начисление 5% процентов
Console.WriteLine($"После начисления 5%: {balance}");
balance /= 2; // разделили счёт пополам с партнёром
Console.WriteLine($"После деления пополам: {balance}");

// === Часть 2. Инкремент и декремент ===
Console.WriteLine();
Console.WriteLine("Постфикс vs префикс");
int lessonNumber = 1;
Console.WriteLine($"lessonNumber++ выводит: {lessonNumber++}");
Console.WriteLine($"После этого lessonNumber = {lessonNumber}");
int weekNumber = 1;
Console.WriteLine($"++weekNumber выводит: {++weekNumber}");
Console.WriteLine($"После этого weekNumber = {weekNumber}");

Console.WriteLine();
Console.WriteLine("Практическая ловушка");
int attempts = 0;
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Попытка №{++attempts}");
Console.WriteLine($"Всего попыток: {attempts}");

// === Часть 3. Операторы сравнения ===
Console.WriteLine();
Console.WriteLine("Операторы сравнения");
double myGrade = 4.6;
double passingGrade = 4.0;
int myAge = 20;
int votingAge = 18;
bool isPassing = myGrade >= passingGrade;
bool isExactAge = myAge == votingAge;
bool canVote = myAge >= votingAge;
bool isNotFailing = myGrade != 2.0;
Console.WriteLine($"Балл {myGrade} >= {passingGrade}: {isPassing}");
Console.WriteLine($"Возраст {myAge} == {votingAge}: {isExactAge}");
Console.WriteLine($"Возраст {myAge} >= {votingAge} (может голосовать): {canVote}");
Console.WriteLine($"Балл {myGrade} != 2.0 (не двойка): {isNotFailing}");

// === Часть 4. Логические операторы и короткое замыкание ===
Console.WriteLine();
Console.WriteLine("Логические операторы");
bool hasPassingGrade = true;
bool hasAttendance = false;
bool hasDebt = true;
bool canGetScholarship = hasPassingGrade && hasAttendance;
bool canRetakeExam = hasPassingGrade || hasAttendance;
bool isDebtFree = !hasDebt;
Console.WriteLine($"Может получить стипендию (оценка И посещаемость): {canGetScholarship}");
Console.WriteLine($"Может пересдать (оценка ИЛИ посещаемость): {canRetakeExam}");
Console.WriteLine($"Нет долгов: {isDebtFree}");

Console.WriteLine();
Console.WriteLine("Короткое замыкание");
bool CheckAndPrint(string label, bool value)
{
    Console.WriteLine($" Вычисляется: {label}");
    return value;
}

Console.WriteLine("Проверяем && (первый операнд false):");
bool resultAnd = CheckAndPrint("A", false) && CheckAndPrint("B", true);
Console.WriteLine($"Результат: {resultAnd}");
Console.WriteLine();
Console.WriteLine("Проверяем || (первый операнд true):");
bool resultOr = CheckAndPrint("C", true) || CheckAndPrint("D", false);
Console.WriteLine($"Результат: {resultOr}");

// === Часть 5. Приоритет операций ===
Console.WriteLine();
Console.WriteLine("Приоритет операций");
int resultNoParens = 2 + 3 * 4;
int resultWithParens = (2 + 3) * 4;
Console.WriteLine($"2 + 3 * 4 = {resultNoParens}");
Console.WriteLine($"(2 + 3) * 4 = {resultWithParens}");
bool logicResult = 5 > 3 && 2 < 4 || false;
bool logicResultParens = (5 > 3 && 2 < 4) || false;
Console.WriteLine($"5>3 && 2<4 || false = {logicResult}");
Console.WriteLine($"(5>3 && 2<4) || false = {logicResultParens}");

// === Часть 6. Итоговая практика: приёмная комиссия ===
Console.WriteLine();
Console.WriteLine("Приёмная комиссия");
Console.Write("Введите средний балл аттестата: ");
double averageGrade = double.Parse(Console.ReadLine());
Console.Write("Введите баллы за экзамен (0-100): ");
int examScore = int.Parse(Console.ReadLine());
Console.Write("Есть льгота? (1 - да, 0 - нет): ");
int benefitInput = int.Parse(Console.ReadLine());

bool hasBenefit = (benefitInput == 1);
bool hasGoodCertificate = averageGrade >= 4.0;
bool hasGoodExam = examScore >= 60;
bool isEligibleByRules = (hasGoodCertificate && hasGoodExam) || hasBenefit;
double totalScore = averageGrade * 10;
totalScore += examScore;

Console.WriteLine();
Console.WriteLine("Результат");
Console.WriteLine($"Хороший аттестат (>= 4.0): {hasGoodCertificate}");
Console.WriteLine($"Хороший экзамен (>= 60): {hasGoodExam}");
Console.WriteLine($"Льгота: {hasBenefit}");
Console.WriteLine($"Проходит по правилам: {isEligibleByRules}");
Console.WriteLine($"Итоговый балл: {totalScore}");

// === Самостоятельное задание 1. Чётное или нечётное — без if ===
Console.WriteLine();
Console.WriteLine("Задание 1. Чётное или нечётное");
Console.Write("Введите целое число: ");
int userNumber = int.Parse(Console.ReadLine());
bool isEven = userNumber % 2 == 0;
Console.WriteLine($"Число {userNumber} чётное: {isEven}");

// === Самостоятельное задание 2. Инкремент в выражении ===
Console.WriteLine();
Console.WriteLine("Задание 2. Инкремент в выражениях");

// Пример 1: присваивание другой переменной
int score = 10;
int oldScore = score++; // сначала присваивается старое значение 10, затем score становится 11
int newScore = ++score; // сначала score увеличивается до 12, затем присваивается 12
Console.WriteLine($"Пример 1 — oldScore (score++): {oldScore}, newScore (++score): {newScore}, итог score: {score}");

// Пример 2: участие в арифметическом выражении
int a = 5;
int sumPost = a++ + 10; // берётся старое значение a = 5 -> 5 + 10 = 15, после чего a становится 6
int b = 5;
int sumPre = ++b + 10; // сначала b становится 6 -> 6 + 10 = 16
Console.WriteLine($"Пример 2 — (a++ + 10) = {sumPost}, (++b + 10) = {sumPre}");

// Пример 3: передача в сравнение
int counter = 3;
bool postCompare = counter++ == 4; // сравнивается старое значение 3 == 4 (False), затем counter становится 4
bool preCompare = ++counter == 5;  // сначала counter становится 5, затем сравнивается 5 == 5 (True)
Console.WriteLine($"Пример 3 — (counter++ == 4): {postCompare}, (++counter == 5): {preCompare}");

// === Самостоятельное задание 3. Калькулятор скидки ===
Console.WriteLine();
Console.WriteLine("Задание 3. Калькулятор скидки");
Console.Write("Введите сумму покупки: ");
double purchaseAmount = double.Parse(Console.ReadLine());
Console.Write("Есть карта постоянного клиента? (1 - да, 0 - нет): ");
int cardInput = int.Parse(Console.ReadLine());
Console.Write("Введите количество товаров в чеке: ");
int itemsCount = int.Parse(Console.ReadLine());

bool hasLoyaltyCard = (cardInput == 1);
bool isEnoughAmount = purchaseAmount >= 3000;
bool isEnoughItems = itemsCount >= 3;
bool eligibleForDiscount = (isEnoughAmount && isEnoughItems) || hasLoyaltyCard;

Console.WriteLine($"Сумма >= 3000: {isEnoughAmount}");
Console.WriteLine($"Товаров >= 3: {isEnoughItems}");
Console.WriteLine($"Есть карта постоянного клиента: {hasLoyaltyCard}");
Console.WriteLine($"Скидка положена: {eligibleForDiscount}");
