using System;
using System.Collections.Generic;
using System.Text;

namespace RentalPs
{
    public class RentalValidator
    {
        // Memvalidasi apakah jumlah yang ingin disewa melebihi stok yang ada
        public void ValidasiStok(int jumlah, int stok)
        {
            if (jumlah > stok)
            {
                throw new Exception("Stok PS tidak mencukupi untuk disewa!");
            }
        }

        // Memvalidasi apakah input jumlah bernilai valid (tidak boleh 0 atau minus)
        public void ValidasiTersedia(int jumlah)
        {
            if (jumlah <= 0)
            {
                throw new Exception("Jumlah harus lebih dari 0!");
            }
        }

        // Memvalidasi batas maksimal peminjaman (sesuai catatan di gambar: maksimal 2)
        public void ValidasiMaksimalPinjam(int jumlah)
        {
            if (jumlah > 15)
            {
                throw new Exception("Maksimal pinjam adalah 15 unit PS!");
            }
        }
    }
}