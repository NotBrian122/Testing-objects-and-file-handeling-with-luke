using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Testing_objects_and_file_handeling_with_luke
{
    internal class Captain : Player
    {
        public string Team { get; set; }


        public Captain(string team, string name, string surname, int age) : base(name, surname, age)
        {
            Team = team;
            _surname = surname;
            this._name = name;
            this.age = age;

        }
        public virtual string GetCaptainInfo()
        {
            return "Team: " + Team + " Name: " + Name + " Surname: " + _surname + " Age: " + age;
        }
    }
}
