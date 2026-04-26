using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TP_MODUL9_103022430002
{
    
    public class Config
    {
        public string UnitSuhu { get; set; }  // "celcius" atau "fahrenheit"
        public int BatasHariDemam { get; set; }  // jumlah hari demam maksimal
        public string PesanDitolak { get; set; } // pesan jika akses ditolak
        public string PesanDiterima { get; set; } // pesan jika akses diterima

        public Config() { }

        public Config(string unit, int batas, string pesanTolak, string pesanTerima)
        {
            UnitSuhu = unit;
            BatasHariDemam = batas;
            PesanDitolak = pesanTolak;
            PesanDiterima = pesanTerima;
        }
    }

    
    public class CovidConfig
    {
        public Config Konfigurasi { get; set; }
        public string FilePath = "covid_config.json";

        public CovidConfig()
        {
            try
            {
                BacaConfigFile();
            }
            catch (Exception)
            {
                SetDefault();
                TulisConfigFile();
            }
        }

        private void SetDefault()
        {
            Konfigurasi = new Config(
                "celcius", 14,
                "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                "Anda dipersilahkan untuk masuk ke gedung ini"
            );
        }

        private void BacaConfigFile()
        {
            string jsonData = File.ReadAllText(FilePath);
            Konfigurasi = JsonSerializer.Deserialize<Config>(jsonData);
        }

        private void TulisConfigFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Konfigurasi, options);
            File.WriteAllText(FilePath, json);
        }

        public void GantiSatuan()
        {
            Konfigurasi.UnitSuhu = (Konfigurasi.UnitSuhu == "celcius") ? "fahrenheit" : "celcius";
            TulisConfigFile();
        }
    }
}