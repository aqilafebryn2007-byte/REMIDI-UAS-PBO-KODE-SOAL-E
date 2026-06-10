using System;
using System.Collections.Generic;
using System.Text;

namespace REMIDI_UAS_QILA_KODE_E
{
    public abstract class SewaKendaraan
    {
        private string namaPenyewa;
        private string idSewa;
        private string tipeMobil;

        private List<RiwayatSewa> riwayatPenyewaan = new List<RiwayatSewa>();

        public SewaKendaraan(string namaPenyewa, string idSewa, string tipeMobil)
        {
            this.namaPenyewa = namaPenyewa;
            this.idSewa = idSewa;
            this.tipeMobil = tipeMobil;
        }
        public string NamaPenyewa
        {
            get { return namaPenyewa; }
            set { namaPenyewa = value; }
        }

        public string IdSewa
        {
            get { return idSewa; }
            set { idSewa = value; }
        }

        public string TipeMobil
        {
            get { return tipeMobil; }
            set { tipeMobil = value; }
        }
        public abstract double HitungTotalSewa(int lamaHari);
        public void TampilInfo()
        {
            Console.WriteLine("Penyewa: " + namaPenyewa + " | ID: " + idSewa + " | Mobil: " + tipeMobil);
        }

        public void TambahSewa(string jenisPaket, int lamaHari, string tanggalSewa)
        {
            RiwayatSewa riwayatBaru = new RiwayatSewa(jenisPaket, lamaHari, tanggalSewa);
            riwayatPenyewaan.Add(riwayatBaru);
        }

        public void CetakRiwayat()
        {
            int nomor = 1;
            foreach (RiwayatSewa r in riwayatPenyewaan)
            {
                Console.WriteLine(nomor + ". " + r.GetJenisPaket() + " | " + r.GetLamaHari() + " hari | " + r.GetTanggalSewa());
                nomor++;
            }
        }
    }

}
