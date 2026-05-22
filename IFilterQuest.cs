using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlnayTur
{
    internal interface IFilterQuest<T>
    {
        bool IsMatch(T item);
    }
}
