using System;
using TP_MODUL9_103022430002;
using TP_MODUL9_103022430002;

namespace TP_MODUL9_103022430002
{
    class Program
    {
        static void Main(string[] args)
        {
            
            CovidConfig konfigurasi = new CovidConfig();

            
            JalankanProgram(konfigurasi);

            Console.WriteLine("\n--- Mengubah Satuan Suhu ---");
            konfigurasi.GantiSatuan(); 

            JalankanProgram(konfigurasi);
        }

        static void JalankanProgram(CovidConfig konfigurasi)
        {
            
            Console.WriteLine($"Berapa suhu badan anda saat ini? Dalam satuan {konfigurasi.Konfigurasi.UnitSuhu}:");
            double suhu = double.Parse(Console.ReadLine());

            Console.WriteLine("Berapa hari yang lalu (perkiraan) anda terakhir merasakan gejala demam?");
            int hari = int.Parse(Console.ReadLine());

            
            bool suhuValid = false;
            if (konfigurasi.Konfigurasi.UnitSuhu == "celcius")
            {
                suhuValid = (suhu >= 36.5 && suhu <= 37.5);
            }
            else if (konfigurasi.Konfigurasi.UnitSuhu == "fahrenheit")
            {
                suhuValid = (suhu >= 97.7 && suhu <= 99.5);
            }

          
            bool hariValid = (hari < konfigurasi.Konfigurasi.BatasHariDemam);

          
            if (suhuValid && hariValid)
            {
                Console.WriteLine(konfigurasi.Konfigurasi.PesanDiterima);
            }
            else
            {
                Console.WriteLine(konfigurasi.Konfigurasi.PesanDitolak);
            }
        }
    }
}