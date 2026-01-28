using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upg7
{
    internal class Närvarande
    {
        public string namn;
        public string närvaro = "Närvarande";
        public string svar;



        public void Meny()
        {


            Console.WriteLine(namn + " är " + närvaro);
            Console.WriteLine("Vill du ändra närvaro status på eleven? J/N");
            svar = Console.ReadLine();

            if (svar == "J".ToLower())
            {
                Närstatus();
            }
            else
            {

            }

        }

        public void Närstatus()
        {
            närvaro = "frånvarande";
            Console.WriteLine("Du har ändrat elevens status till " + närvaro);
        }


    }
    
    }

