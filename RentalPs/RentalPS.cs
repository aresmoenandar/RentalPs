using System;
using System.Collections.Generic;
using System.Text;


namespace RentalPs
{
    public class RentalPS
    {
        // Nilai stok awal sesuai catatan pada gambar
        private int stok = 100;

        // Objek untuk memanggil method validasi (Dependency / uses)
        private RentalValidator validator;

        // Constructor untuk menginisialisasi validator
        public RentalPS()
        {
            validator = new RentalValidator();
        }

        // Method untuk menyewa PS
        public void sewa(int jumlah)
        {
            // Memanggil aturan validasi sebelum mengurangi stok
            validator.ValidasiTersedia(jumlah);
            validator.ValidasiMaksimalPinjam(jumlah);
            validator.ValidasiStok(jumlah, stok);

            // Jika semua validasi di atas lolos (tidak ada error), maka stok dikurangi
            stok -= jumlah;
        }

        // Method untuk mengembalikan PS
        public void kembalikan(int jumlah)
        {
            // Validasi agar jumlah yang dikembalikan masuk akal (lebih dari 0)
            validator.ValidasiTersedia(jumlah);

            // Menambahkan jumlah PS yang dikembalikan ke dalam stok
            stok += jumlah;
        }

        // Method untuk mengambil nilai stok saat ini
        public int getStok()
        {
            return stok;
        }
    }
}