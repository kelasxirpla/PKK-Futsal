using System;
using System.Windows.Forms;

namespace PKK_Futsal
{
    /// <summary>
    /// Kelas ini bertugas mengecek dan memperbarui status booking secara otomatis.
    ///
    /// Cara kerja:
    /// - Setiap 1 menit, cek semua booking yang statusnya masih 'booking'
    /// - Jika waktu selesai booking sudah lewat dari waktu sekarang → ubah ke 'selesai'
    /// - Contoh: booking tanggal 10 Mei jam 14:00-16:00
    ///   Jika sekarang sudah jam 16:01 → status diubah jadi 'selesai'
    /// </summary>
    public static class StatusUpdater
    {
        // Timer yang berjalan di background selama aplikasi aktif
        private static Timer _timer;

        /// <summary>
        /// Mulai timer — panggil ini saat aplikasi pertama dibuka (di Fadmin/Fpetugas Load)
        /// </summary>
        public static void Mulai()
        {
            // Jika timer sudah berjalan, tidak perlu mulai lagi
            if (_timer != null) return;

            _timer = new Timer();

            // Interval = 60.000 ms = 1 menit
            // Artinya setiap 1 menit sekali, cek status booking
            _timer.Interval = 60000;

            _timer.Tick += (s, e) => UpdateStatusOtomatis();

            _timer.Start();

            // Langsung cek saat pertama kali dijalankan (tidak perlu tunggu 1 menit)
            UpdateStatusOtomatis();
        }

        /// <summary>
        /// Hentikan timer — panggil ini saat aplikasi ditutup (opsional)
        /// </summary>
        public static void Hentikan()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
        }

        /// <summary>
        /// Logika utama: update status booking yang sudah selesai.
        ///
        /// Query SQL yang digunakan:
        /// UPDATE tpemesanan
        /// SET status = 'selesai'
        /// WHERE status = 'booking'
        ///   AND CONCAT(tgl_pemesanan, ' ', waktu_selesai) < NOW()
        ///
        /// Penjelasan:
        /// - CONCAT(tgl_pemesanan, ' ', waktu_selesai) = gabungkan tanggal + jam selesai
        ///   Contoh: '2026-05-10' + ' ' + '16:00:00' = '2026-05-10 16:00:00'
        /// - NOW() = waktu sekarang di server MySQL
        /// - Jika waktu selesai < sekarang → booking sudah lewat → ubah ke 'selesai'
        /// </summary>
        public static void UpdateStatusOtomatis()
        {
            try
            {
                DB.CRUD(
                    "UPDATE tpemesanan " +
                    "SET status = 'selesai' " +
                    "WHERE status = 'booking' " +
                    "AND CONCAT(tgl_pemesanan, ' ', waktu_selesai) < NOW()"
                );
            }
            catch
            {
                // Jika gagal (misal database tidak terhubung), abaikan saja
                // Akan dicoba lagi di interval berikutnya
            }
        }
    }
}
