namespace RentalPs
{
    public partial class Form1 : Form
    {
        // 1. Inisialisasi object dari class RentalPS
        RentalPS rental = new RentalPS();

        public Form1()
        {
            InitializeComponent();
            // Tampilkan stok awal saat form pertama kali dimuat
            TampilkanStok();
        }

        // Method untuk memperbarui teks pada Label Stok
        private void TampilkanStok()
        {
            lblStok.Text = rental.getStok().ToString();
        }

        // Event handler klik tombol SEWA (Stok Berkurang)
        private void btnSewa_Click(object sender, EventArgs e)
        {
            try
            {
                // Ambil nilai dari TextBox txtJumlah
                int jumlahInput = int.Parse(txtJumlah.Text);

                // Panggil method sewa (Validasi akan berjalan di sini)
                rental.sewa(jumlahInput);

                // Update label stok di UI
                TampilkanStok();

                // Munculkan pesan sukses
                MessageBox.Show($"Berhasil menyewa {jumlahInput} unit PS.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kosongkan TextBox setelah berhasil
                txtJumlah.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Harap masukkan angka yang valid pada kolom Jumlah!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Menangkap error jika melebihi batas pinjam (maks 2) atau stok kurang
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Event handler klik tombol BALIK (Stok Bertambah)
        private void btnBalik_Click(object sender, EventArgs e)
        {
            try
            {
                // Ambil nilai dari TextBox txtJumlah
                int jumlahInput = int.Parse(txtJumlah.Text);

                // Panggil method kembalikan
                rental.kembalikan(jumlahInput);

                // Update label stok di UI
                TampilkanStok();

                // Munculkan pesan sukses
                MessageBox.Show($"Berhasil mengembalikan {jumlahInput} unit PS.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kosongkan TextBox setelah berhasil
                txtJumlah.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Harap masukkan angka yang valid pada kolom Jumlah!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Menangkap error jika input jumlah tidak valid (misal: 0 atau minus)
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lblStok_Click(object sender, EventArgs e)
        {

        }

    }
}
