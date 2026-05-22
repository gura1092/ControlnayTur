using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlnayTur
{
    internal class ActiveQuest : IFilterQuest<InfoQuest>
    {
        public bool IsMatch(InfoQuest quest)
        {
            return quest.Status == "Active";
        }
    }
}
