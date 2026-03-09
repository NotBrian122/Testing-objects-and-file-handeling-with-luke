using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_objects_and_file_handeling_with_luke
{
    internal class Player 
    {
        public string _name;

        public string _surname;

        public string Name
        {
            get {
                if (_name == null) 
                { return "No name"; }
                else
                    return _name; 
            }
            set { value = _name; }
        }
        public string Surname {
            get { return _surname; }
            set { value = _surname; }
        }

        public int age { get; set; }


        public Player() { }


        public Player(string name, string surname, int age)
        {
            _name = name;
            _surname = surname;
            this.age = age;
        }

    
        public override string ToString()
        {
            return "Name: " + Name + " Surname: " + Surname;
        }
   
    }
}
