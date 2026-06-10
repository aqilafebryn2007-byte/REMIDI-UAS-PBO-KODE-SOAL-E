using REMIDI_UAS_QILA_KODE_E;
using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        int lamaSewa = 2;
        string tanggal = "14-10-2025";

        SewaPremium sewa1 = new SewaPremium("Dika", "R001", "Avanza", 250000, 150000);

        sewa1.TambahSewa("Premium", lamaSewa, tanggal);

        sewa1.TampilInfo();
        Console.WriteLine("Total Sewa: Rp " + sewa1.HitungTotalSewa(lamaSewa));
        sewa1.CetakRiwayat();

        Console.ReadLine();
    }
}