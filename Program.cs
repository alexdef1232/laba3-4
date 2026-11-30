using labor3.Models;
using labor3.Parsers;
using labor3.Services;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int targetLength = 5;
const string OutputFile = "output.xml";
string inputPath = args.Length > 0 ? args[0] : "input.txt";

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Файл '{inputPath}' не найден.");
    Console.WriteLine("Создайте файл input.txt рядом с программой или передайте путь аргументом.");
    Console.WriteLine("Пример: dotnet run -- mytext.txt");
    return;
}

string content = File.ReadAllText(inputPath);

ITextParser parser = new RegexParser();
Text text = parser.Parse(content);

Console.WriteLine("Исходный текст: ");
Console.WriteLine(text);
Console.WriteLine();

var analyzer = new TextAnalyzer(text);

analyzer.PrintSentencesByWordCount();
Console.WriteLine();

analyzer.PrintSentencesByLength();
Console.WriteLine();

analyzer.PrintWordsInQuestions(targetLength);
Console.WriteLine();

analyzer.RemoveWordsStartingWithConsonant(targetLength);
Console.WriteLine();

analyzer.ReplaceWords(targetLength, "*");
Console.WriteLine();

var stopWords = new StopWordProvider();
try
{
    stopWords.LoadFromFiles("stopwords_ru.txt", "stopwords_en.txt");
    analyzer.RemoveStopWords(stopWords.StopWords);
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: не удалось загрузить стоп-слова: {0}", ex.Message);
}
try
{
    TextXmlSerializer.Serialize(text, OutputFile);
    Console.WriteLine("Текст успешно экспортирован в {0}", OutputFile);

    var restored = TextXmlSerializer.Deserialize(OutputFile);
    Console.WriteLine("Текст после всех операций (из XML):");
    Console.WriteLine(restored);
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: проблема при работе с XML: {0}", ex.Message);
}
Console.WriteLine("Конкорданс:");
Console.WriteLine(text.GetConcordanceString());
Console.WriteLine();