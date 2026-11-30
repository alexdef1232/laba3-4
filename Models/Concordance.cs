using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labor3.Models;
public sealed class ConcordanceEntry
{
    public string Word { get; }
    public int Frequency { get; }
    public IReadOnlyList<int> LineNumbers { get; }

    public ConcordanceEntry(string word, int frequency, IReadOnlyList<int> lineNumbers)
    {
        Word = word;
        Frequency = frequency;
        LineNumbers = lineNumbers;
    }

    public override string ToString() => $"{Word}. {Frequency}: {string.Join(" ", LineNumbers)}";
}