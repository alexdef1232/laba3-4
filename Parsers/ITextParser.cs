using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labor3.Parsers;
using labor3.Models;
public interface ITextParser
{
    Text Parse(string content);
}