using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labor3.Models;
public abstract class Token
{
    public string Value { get; }

    protected Token(string value)
    {
        Value = value ?? throw new System.ArgumentNullException(nameof(value));
    }

    public override string ToString() => Value;
}
