using System;
using System.Collections.Generic;
using System.Text;

namespace REMIDI_UAS_QILA_KODE_E
{
    public class SewaRegular : SewaKendaraan 
    {
        private double hargaPerHari;

        public SewaRegular(string namaPenyewa, string idSewa, string tipeMobil, double hargaPerHari)
            : base(namaPenyewa, idSewa, tipeMobil)
        {
            this.hargaPerHari = hargaPerHari;
        }
        public override double HitungTotalSewa(int lamaHari)
        {
            return lamaHari * hargaPerHari;
        }
    }
}
