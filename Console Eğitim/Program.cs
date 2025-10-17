using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_Eğitim
{
    class Program
    {
        static void Main(string[] args)
        {
            string adi = "Okan", soyadi = "Doğan";
            int yaş = 26, kilo = 80, boy = 168;
            Console.Write("Adı Soyadı:{0} {1} Boyu:{2} kilosu:{3}yaşı:{4}", adi, soyadi, boy, kilo, yaş);
            Console.ReadKey();

        }
    }
}
