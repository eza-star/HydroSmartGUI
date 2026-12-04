using System;
using System.Collections.Generic;
using HydroSmart.Models;

namespace HydroSmart.Services
{
    public class NutrisiService
    {
        private readonly List<CatatanNutrisi> _data = new();
        private int _nextId = 1;

        public List<CatatanNutrisi> Semua()
        {
            return new List<CatatanNutrisi>(_data);
        }

        public CatatanNutrisi Tambah(string namaTanaman, double ph, int tds, double suhu,
            double phMin, double phMax, int tdsMin, int tdsMax)
        {
            CatatanNutrisi c = new CatatanNutrisi
            {
                Id = _nextId++,
                NamaTanaman = namaTanaman,
                Waktu = DateTime.Now,
                PH = ph,
                Tds = tds,
                Suhu = suhu,
                StatusPH = ph >= phMin && ph <= phMax ? "Normal" : "Tidak Normal",
                StatusTds = tds >= tdsMin && tds <= tdsMax ? "Normal" : "Tidak Normal",
                StatusSuhu = suhu >= 18 && suhu <= 30 ? "Normal" : "Tidak Normal"
            };
            _data.Add(c);
            return c;
        }

        public string BuatRekomendasi(double ph, int tds, double suhu,
            double phMin, double phMax, int tdsMin, int tdsMax)
        {
            List<string> rekomendasi = new List<string>();

            if (ph < phMin)
                rekomendasi.Add("pH terlalu rendah: naikkan pH larutan menggunakan larutan pH Up secara bertahap dan cek ulang.");
            else if (ph > phMax)
                rekomendasi.Add("pH terlalu tinggi: turunkan pH larutan menggunakan larutan pH Down secara bertahap dan cek ulang.");

            if (tds < tdsMin)
                rekomendasi.Add("TDS terlalu rendah: tambahkan nutrisi AB Mix sesuai takaran tanaman, lalu aduk dan ukur kembali.");
            else if (tds > tdsMax)
                rekomendasi.Add("TDS terlalu tinggi: kurangi konsentrasi nutrisi dengan menambahkan air bersih secara bertahap, lalu ukur kembali.");

            if (suhu < 18)
                rekomendasi.Add("Suhu air terlalu rendah: pindahkan sistem ke lokasi yang lebih hangat atau gunakan penghangat air hidroponik.");
            else if (suhu > 30)
                rekomendasi.Add("Suhu air terlalu tinggi: turunkan suhu menggunakan shading, pendingin air, atau aerator tambahan.");

            if (rekomendasi.Count == 0)
                return "Semua parameter sudah sesuai. Pertahankan kondisi larutan dan lakukan monitoring dengan rutin.";

            return string.Join("\r\n", rekomendasi);
        }

        public bool Hapus(int id)
        {
            CatatanNutrisi catatan = _data.Find(c => c.Id == id);
            if (catatan == null) return false;
            return _data.Remove(catatan);
        }

        public bool HapusSemua()
        {
            if (_data.Count == 0) return false;
            _data.Clear();
            _nextId = 1;
            return true;
        }
    }
}
