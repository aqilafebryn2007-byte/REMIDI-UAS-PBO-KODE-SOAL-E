using System;
using System.Collections.Generic;
using System.Text;

namespace REMIDI_UAS_QILA_KODE_E
{
    public class SewaPremium : SewaKendaraan
    {
        private double hargaPerHari;
        private double biayaSopir;

        public SewaPremium(string namaPenyewa, string idSewa, string tipeMobil, double hargaPerHari, double biayaSopir)
            : base(namaPenyewa, idSewa, tipeMobil)
        {
            this.hargaPerHari = hargaPerHari;
            this.biayaSopir = biayaSopir;
        }

        public override double HitungTotalSewa(int lamaHari)
        {
            return (lamaHari * hargaPerHari) + biayaSopir;
        }
    }
}
