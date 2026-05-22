using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlnayTur
{
    internal class InfoQuest
    {
        private string namequest;
        private string statusquest;
        private int gold;

        public InfoQuest(string namequest, string statusquest, int gold)
        {
            this.namequest = namequest;
            this.statusquest = statusquest;
            this.gold = gold;
        }
        public int Gold { get { return gold; } }
        public string Status {  get { return statusquest; } }

        public string Name {  get { return namequest; } }
        public void Info()
        {
            Console.WriteLine($"Название квеста: {namequest}, Статус: {statusquest}, Золото: {gold}.");
        }
    }
}
