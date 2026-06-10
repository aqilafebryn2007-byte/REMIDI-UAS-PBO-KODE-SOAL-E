using System;
using System.Collections.Generic;
using System.Text;

namespace REMIDI_UAS_QILA_KODE_E
{
    internal class RiwayatSewa
    {
        private string jenisPaket;
        private int lamaHari;
        private string tanggalSewa;


        public RiwayatSewa(string jenisPaket, int lamaHari, string tanggalSewa)
        {
            this.jenisPaket = jenisPaket;
            this.lamaHari = lamaHari;
            this.tanggalSewa = tanggalSewa;
        }
        
        public string GetJenisPaket() { return this.jenisPaket; }
        public int GetLamaHari() { return this.lamaHari; }
        public string GetTanggalSewa() { return this.tanggalSewa; }
    }
}
