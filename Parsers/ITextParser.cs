using labor3.Models;
namespace labor3.Parsers;
public interface ITextParser
{
    Text Parse(string content);
}