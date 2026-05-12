using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konzol
{
    class Auto
    {
        public Auto(string marka, string tipus, int gyartasiEv, double fogyasztas, int megtettKm)
        {
            Marka = marka;
            Tipus = tipus;
            GyartasiEv = gyartasiEv;
            Fogyasztas = fogyasztas;
            MegtettKm = megtettKm;
        }

        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int GyartasiEv { get; set; }
        public double Fogyasztas { get; set; }
        public int MegtettKm { get; set; }

        public int Eletkor()
        {
            return DateTime.Now.Year - GyartasiEv;
        }

        public double UzemanyagFelhasznalas()
        {
            return (double)Fogyasztas * (MegtettKm / 100);
        }

        public double AtlagFogyasztas_Kmre()
        {
            return Fogyasztas / 100;
        }

        public void AdatKiiras()
        {
            Console.WriteLine($"Autó adatai:\nMárka: {Marka}\nTípus: {Tipus}\nGyártási év: {GyartasiEv}\nÉletkor: {Eletkor()}\nFogyasztás: {Fogyasztas} l/100km\nMegtett kilométer: {MegtettKm} km\nÖsszesen felhasznált üzemanyag: {UzemanyagFelhasznalas()} liter\nÁtlagos fogyasztás 1 km-re: {AtlagFogyasztas_Kmre()} liter/km");
        }
    }
}
