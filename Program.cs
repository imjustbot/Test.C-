using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Threading;
using System.Collections.Generic;
using System.Xml.Schema;
using System.Globalization;
using System.Xml.Linq;
using System.Net;

namespace WriteLines
{
    class Program
    {
        static void Main(string[] args)
        {  


            
            incontro("Marco", 14, 30);

        }   
        
        static void incontro(string nome = "boh", int ore = 16, int minuti = 00)
        {
            Console.WriteLine($"Ciao {nome}, ci vediamo alle {ore}:{minuti}");
        }
    }
}