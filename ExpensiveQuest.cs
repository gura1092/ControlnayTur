using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlnayTur
{
    internal class ExpensiveQuest : IFilterQuest<InfoQuest>
    {
        private readonly int minGold;

        public ExpensiveQuest(int minGold = 200)
        {
            this.minGold = minGold;
        }

        public bool IsMatch(InfoQuest quest)
        {
            return quest.Gold >= minGold;
        }
    }
}
