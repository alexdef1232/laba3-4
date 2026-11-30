using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labor3.Services;

using labor3.Models;

public sealed class TextAnalyzer
{
    private readonly Text _text;

    public TextAnalyzer(Text text)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
    }


    public void PrintSentencesByWordCount()
    {
        Console.WriteLine("Предложения по возрастанию количества слов: ");
        foreach (var sentence in _text.GetSentencesByWordCount())
            Console.WriteLine("{0} слов {1}", sentence.WordCount, sentence);
    }


    public void PrintSentencesByLength()
    {
        Console.WriteLine("Предложения по возрастанию длины: ");
        foreach (var sentence in _text.GetSentencesByLength())
            Console.WriteLine("{0} симв {1}", sentence.Length, sentence);
    }


    public void PrintWordsInQuestions(int length)
    {
        Console.WriteLine("Слова длины {0} в вопросительных предложениях: ", length);
        var words = _text.FindWordsInQuestions(length).ToList();
        if (words.Count == 0)
        {
            Console.WriteLine("Не найдено");
            return;
        }
        foreach (var w in words)
            Console.WriteLine(w);
    }

    public void RemoveWordsStartingWithConsonant(int length)
    {
        _text.RemoveWordsStartingWithConsonant(length);
        Console.WriteLine("Удалены слова длины {0}, начинающиеся с согласной", length);
    }

    public void ReplaceWords(int length, string replacement)
    {
        _text.ReplaceWords(length, replacement);
        Console.WriteLine("Слова длины {0} заменены на \"{1}\".", length, replacement);
    }
    public void RemoveStopWords(ISet<string> stopWords)
    {
        _text.RemoveStopWords(stopWords);
        Console.WriteLine("Удалено стоп-слов: {0}", stopWords.Count);
    }
}
