




using System.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
namespace KantinOtomasyonu

{
    public partial class Form1 : Form
    {
        private System.ComponentModel.BindingList<Urun> urunler =
            new System.ComponentModel.BindingList<Urun>();
        private System.ComponentModel.BindingList<Satis> satislar =
    new System.ComponentModel.BindingList<Satis>();

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;


        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            VerileriKaydet();
        }


        private void VerileriKaydet()
        {
            string klasor = Application.LocalUserAppDataPath;

            if (!Directory.Exists(klasor))
                Directory.CreateDirectory(klasor);

            XmlSerializer urunSerializer =
                new XmlSerializer(typeof(List<Urun>));

            using (FileStream dosya = File.Create(
                Path.Combine(klasor, "urunler.xml")))
            {
                urunSerializer.Serialize(dosya, urunler.ToList());
            }

            XmlSerializer satisSerializer =
                new XmlSerializer(typeof(List<Satis>));

            using (FileStream dosya = File.Create(
                Path.Combine(klasor, "satislar.xml")))
            {
                satisSerializer.Serialize(dosya, satislar.ToList());
            }
        }

        private void VerileriYukle()
        {
            string klasor = Application.LocalUserAppDataPath;

            string urunDosyasi = Path.Combine(klasor, "urunler.xml");
            string satisDosyasi = Path.Combine(klasor, "satislar.xml");

            if (File.Exists(urunDosyasi))
            {
                XmlSerializer serializer =
                    new XmlSerializer(typeof(List<Urun>));

                using (FileStream dosya = File.OpenRead(urunDosyasi))
                {
                    List<Urun> kayitliUrunler =
                        (List<Urun>)serializer.Deserialize(dosya);

                    urunler.Clear();

                    foreach (Urun urun in kayitliUrunler)
                        urunler.Add(urun);
                }
            }

            if (File.Exists(satisDosyasi))
            {
                XmlSerializer serializer =
                    new XmlSerializer(typeof(List<Satis>));

                using (FileStream dosya = File.OpenRead(satisDosyasi))
                {
                    List<Satis> kayitliSatislar =
                        (List<Satis>)serializer.Deserialize(dosya);

                    satislar.Clear();

                    foreach (Satis satis in kayitliSatislar)
                        satislar.Add(satis);
                }
            }
        }

        private void dgvUrunler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();

            pnlAnaSayfa.Visible = true;
            pnlUrunYonetimi.Visible = false;
            pnlSatis.Visible = false;
            pnlRaporlar.Visible = false;
            pnlStok.Visible = false;

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;

            pnlAnaSayfa.BringToFront();

            cmbSatisUrun.DataSource = null;
            cmbSatisUrun.DataSource = urunler;
            cmbSatisUrun.DisplayMember = "UrunAdi";

            dgvUrunler.Rows.Clear();

            for (int i = 0; i < urunler.Count; i++)
            {
                Urun urun = urunler[i];

                dgvUrunler.Rows.Add(
                    i + 1,
                    urun.UrunAdi,
                    urun.Kategori,
                    urun.Fiyat,
                    urun.Stok
                );
            }

            AnaSayfaGuncelle();
            StokListesiniGuncelle();
        }
        private void AnaSayfaGuncelle()
        {
            lblToplamUrun.Text = urunler.Count.ToString();

            lblAnaGunlukSatis.Text = satislar
                .Count(s => s.Tarih.Date == DateTime.Today).ToString();

            lblAnaToplamGelir.Text = satislar
                .Where(s => s.Tarih.Date == DateTime.Today)
                .Sum(s => s.ToplamTutar).ToString("C2");

            lblAnaKritikStok.Text = urunler
                .Count(u => u.Stok <= u.KritikStok).ToString();

            dgvAnaSonSatislar.Rows.Clear();

            foreach (Satis satis in satislar.OrderByDescending(s => s.Tarih).Take(5))
            {
                dgvAnaSonSatislar.Rows.Add(
                    satis.UrunAdi,
                    satis.Adet,
                    satis.Tarih.ToString("dd.MM.yyyy"),
                    satis.ToplamTutar.ToString("C2")
                );
            }
        }

        private void SayfaGoster(Panel secilenPanel)
        {
            pnlAnaSayfa.Visible = false;
            pnlUrunYonetimi.Visible = false;
            pnlSatis.Visible = false;
            pnlRaporlar.Visible = false;
            pnlStok.Visible = false;

            secilenPanel.Visible = true;
            secilenPanel.BringToFront();
        }
        private void lblStok_Click(object sender, EventArgs e)
        {

        }

        private void lblBaşlık_Click(object sender, EventArgs e)
        {

        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBaşlık_Click_1(object sender, EventArgs e)
        {

        }

        private void lblBaşlık_Click_2(object sender, EventArgs e)
        {

        }

        private void lblGenelToplam_Click(object sender, EventArgs e)
        {

        }

        private void dgvSatisRaporu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void lblSonSatislar_Click(object sender, EventArgs e)
        {

        }

        private void dgvAnaSonSatislar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlAnaSayfa);
            AnaSayfaGuncelle();
        }

        private void btnUrun_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlUrunYonetimi);
        }

        private void btnSatış_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlSatis);
        }


        private void btnRapor_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlRaporlar);
            btnRaporGoruntule.PerformClick();
        }
        private void pnlUrunYonetimi_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlAnaSayfa_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUrunEkleYeni_Click(object sender, EventArgs e)
        {
            if (txtUrunAdi.Text.Trim() == "" ||
                txtKategori.Text.Trim() == "" ||
                txtFiyat.Text.Trim() == "" ||
                txtStok.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            decimal fiyat;
            int stok;

            if (!decimal.TryParse(txtFiyat.Text, out fiyat) ||
                !int.TryParse(txtStok.Text, out stok))
            {
                MessageBox.Show("Fiyat veya stok bilgisi hatalı!");
                return;
            }

            if (fiyat < 0 || stok < 0)
            {
                MessageBox.Show("Fiyat ve stok negatif olamaz!");
                return;
            }

            Urun yeniUrun = new Urun()
            {
                UrunAdi = txtUrunAdi.Text.Trim(),
                Kategori = txtKategori.Text.Trim(),
                Fiyat = fiyat,
                Stok = stok,
                KritikStok = 5
            };

            urunler.Add(yeniUrun);

            dgvUrunler.Rows.Add(
                urunler.Count,
                yeniUrun.UrunAdi,
                yeniUrun.Kategori,
                yeniUrun.Fiyat,
                yeniUrun.Stok
            );

            AnaSayfaGuncelle();
            VerileriKaydet();
            MessageBox.Show("Ürün başarıyla eklendi!");

            txtUrunAdi.Clear();
            txtKategori.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
        }
        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ürünü seçin!");
                return;
            }

            DataGridViewRow seciliSatir = dgvUrunler.SelectedRows[0];

            Urun secilenUrun = seciliSatir.Tag as Urun;

            if (secilenUrun == null)
            {
                int index = seciliSatir.Index;

                if (index < 0 || index >= urunler.Count)
                    return;

                secilenUrun = urunler[index];
            }

            decimal fiyat;
            int stok;

            if (txtUrunAdi.Text.Trim() == "" ||
                txtKategori.Text.Trim() == "" ||
                !decimal.TryParse(txtFiyat.Text, out fiyat) ||
                !int.TryParse(txtStok.Text, out stok))
            {
                MessageBox.Show("Lütfen geçerli ürün bilgileri girin!");
                return;
            }

            if (fiyat < 0 || stok < 0)
            {
                MessageBox.Show("Fiyat ve stok negatif olamaz!");
                return;
            }

            secilenUrun.UrunAdi = txtUrunAdi.Text.Trim();
            secilenUrun.Kategori = txtKategori.Text.Trim();
            secilenUrun.Fiyat = fiyat;
            secilenUrun.Stok = stok;

            seciliSatir.SetValues(
                urunler.IndexOf(secilenUrun) + 1,
                secilenUrun.UrunAdi,
                secilenUrun.Kategori,
                secilenUrun.Fiyat,
                secilenUrun.Stok
            );

            seciliSatir.Tag = secilenUrun;

            AnaSayfaGuncelle();
            VerileriKaydet();

            MessageBox.Show("Ürün başarıyla güncellendi!");
        }
        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin!");
                return;
            }

            DataGridViewRow seciliSatir = dgvUrunler.SelectedRows[0];

            Urun silinecekUrun = seciliSatir.Tag as Urun;

            if (silinecekUrun == null)
            {
                int index = seciliSatir.Index;

                if (index < 0 || index >= urunler.Count)
                    return;

                silinecekUrun = urunler[index];
            }

            DialogResult cevap = MessageBox.Show(
                "Seçilen ürünü silmek istediğinize emin misiniz?",
                "Ürün Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                urunler.Remove(silinecekUrun);

                dgvUrunler.Rows.Remove(seciliSatir);

                for (int i = 0; i < dgvUrunler.Rows.Count; i++)
                {
                    dgvUrunler.Rows[i].Cells["colUrunID"].Value = i + 1;
                }

                AnaSayfaGuncelle();
                VerileriKaydet();

                MessageBox.Show("Ürün başarıyla silindi!");
            }
        }
        private void btnUrunAra_Click(object sender, EventArgs e)
        {
            string aranan = txtUrunAra.Text.Trim().ToLower();

            dgvUrunler.Rows.Clear();

            int id = 1;

            foreach (Urun urun in urunler)
            {
                if (urun.UrunAdi.ToLower().Contains(aranan))
                {
                    int satirIndex = dgvUrunler.Rows.Add(
      id,
      urun.UrunAdi,
      urun.Kategori,
      urun.Fiyat,
      urun.Stok
  );

                    dgvUrunler.Rows[satirIndex].Tag = urun;

                    id++;
                }
            }

            if (dgvUrunler.Rows.Count == 0)
            {
                MessageBox.Show("Aradığınız ürün bulunamadı!");
            }
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            if (cmbSatisUrun.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir ürün seçin!");
                return;
            }

            Urun secilenUrun = cmbSatisUrun.SelectedItem as Urun;
            int adet = (int)nudSatisMiktar.Value;

            if (secilenUrun == null || adet <= 0)
            {
                MessageBox.Show("Geçerli bir ürün ve miktar seçin!");
                return;
            }

            DataGridViewRow mevcutSatir = null;

            foreach (DataGridViewRow satir in dgvSatisSepet.Rows)
            {
                if (satir.IsNewRow) continue;

                if (satir.Cells["colSatisUrunAdi"].Value.ToString() == secilenUrun.UrunAdi)
                {
                    mevcutSatir = satir;
                    break;
                }
            }

            int mevcutAdet = 0;

            if (mevcutSatir != null)
            {
                mevcutAdet = Convert.ToInt32(
                    mevcutSatir.Cells["colSatisMiktar"].Value
                );
            }

            if (mevcutAdet + adet > secilenUrun.Stok)
            {
                MessageBox.Show("Yeterli stok bulunmuyor!");
                return;
            }

            int yeniAdet = mevcutAdet + adet;
            decimal toplam = secilenUrun.Fiyat * yeniAdet;

            if (mevcutSatir != null)
            {
                mevcutSatir.Cells["colSatisMiktar"].Value = yeniAdet;
                mevcutSatir.Cells["colSatisToplamTutar"].Value = toplam;
            }
            else
            {
                dgvSatisSepet.Rows.Add(
                    secilenUrun.UrunAdi,
                    secilenUrun.Fiyat,
                    adet,
                    secilenUrun.Fiyat * adet
                );
            }

            decimal genelToplam = 0;

            foreach (DataGridViewRow satir in dgvSatisSepet.Rows)
            {
                if (satir.IsNewRow) continue;

                genelToplam += Convert.ToDecimal(
                    satir.Cells["colSatisToplamTutar"].Value
                );
            }

            lblGenelToplam.Text = genelToplam.ToString("C2");
        }

        private void btnSatisTamamla_Click(object sender, EventArgs e)
        {
            if (dgvSatisSepet.Rows.Count == 0 ||
       (dgvSatisSepet.Rows.Count == 1 && dgvSatisSepet.Rows[0].IsNewRow))
            {
                MessageBox.Show("Sepetiniz boş!");
                return;
            }

            // Önce bütün ürünlerin stoklarını kontrol et.
            foreach (DataGridViewRow satir in dgvSatisSepet.Rows)
            {
                if (satir.IsNewRow) continue;

                string urunAdi = satir.Cells["colSatisUrunAdi"].Value.ToString();
                int adet = Convert.ToInt32(satir.Cells["colSatisMiktar"].Value);

                Urun urun = urunler.FirstOrDefault(u => u.UrunAdi == urunAdi);

                if (urun == null || adet > urun.Stok)
                {
                    MessageBox.Show(urunAdi + " için yeterli stok bulunmuyor!");
                    return;
                }
            }

            // Stoklar uygunsa satışları kaydet.
            foreach (DataGridViewRow satir in dgvSatisSepet.Rows)
            {
                if (satir.IsNewRow) continue;

                string urunAdi = satir.Cells["colSatisUrunAdi"].Value.ToString();
                int adet = Convert.ToInt32(satir.Cells["colSatisMiktar"].Value);
                decimal fiyat = Convert.ToDecimal(satir.Cells["colSatisBirimFiyat"].Value);
                decimal toplam = Convert.ToDecimal(satir.Cells["colSatisToplamTutar"].Value);

                Urun urun = urunler.First(u => u.UrunAdi == urunAdi);

                urun.Stok -= adet;

                satislar.Add(new Satis()
                {
                    UrunAdi = urun.UrunAdi,
                    Adet = adet,
                    BirimFiyat = fiyat,
                    ToplamTutar = toplam,
                    Tarih = DateTime.Now
                });
            }

            // Ürün tablosunu güncelle.
            dgvUrunler.Rows.Clear();

            for (int i = 0; i < urunler.Count; i++)
            {
                Urun urun = urunler[i];

                dgvUrunler.Rows.Add(
                    i + 1,
                    urun.UrunAdi,
                    urun.Kategori,
                    urun.Fiyat,
                    urun.Stok
                );
            }

            // Ana sayfayı güncelle.
            AnaSayfaGuncelle();
            VerileriKaydet();
            StokListesiniGuncelle();

            // Sepeti temizle.
            dgvSatisSepet.Rows.Clear();
            lblGenelToplam.Text = 0m.ToString("C2");

            MessageBox.Show("Satış başarıyla tamamlandı!");
        }


        private void StokListesiniGuncelle()
        {
            dgvStok.Rows.Clear();

            List<string> kritikUrunler = new List<string>();

            foreach (Urun urun in urunler)
            {
                string durum = urun.Stok <= urun.KritikStok
                    ? "Kritik Stok"
                    : "Yeterli";

                dgvStok.Rows.Add(
                    urun.UrunAdi,
                    urun.Kategori,
                    urun.Stok,
                    urun.KritikStok,
                    durum
                );

                if (urun.Stok <= urun.KritikStok)
                {
                    kritikUrunler.Add(
                        urun.UrunAdi + " - " + urun.Stok + " adet"
                    );
                }
            }

            if (kritikUrunler.Count > 0)
            {
                lblKritikUyari.Text =
                    "⚠ Kritik Stoktaki Ürünler ("
                    + kritikUrunler.Count + "):\n"
                    + string.Join("\n", kritikUrunler);
            }
            else
            {
                lblKritikUyari.Text =
                    "Kritik stokta ürün bulunmuyor.";
            }
        }


        private void btnStokGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvStok.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen stok miktarını değiştirmek istediğiniz ürünü seçin!");
                return;
            }

            int index = dgvStok.SelectedRows[0].Index;

            if (index < 0 || index >= urunler.Count)
                return;

            Urun secilenUrun = urunler[index];

            secilenUrun.Stok = (int)nudYeniStok.Value;

            StokListesiniGuncelle();
            AnaSayfaGuncelle();
            VerileriKaydet();

            MessageBox.Show("Stok miktarı başarıyla güncellendi!");
        }

        private void dgvStok_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int index = e.RowIndex;

            if (index >= urunler.Count)
                return;

            Urun secilenUrun = urunler[index];

            lblStokMiktar.Text = secilenUrun.Stok.ToString();
            nudYeniStok.Value = secilenUrun.Stok;
        }

        private void pnlStok_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnRaporGoruntule_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dtpBaslangic.Value.Date;
            DateTime bitis = dtpBitis.Value.Date.AddDays(1).AddTicks(-1);
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden sonra olamaz.");
                return;
            }

            var raporSatislari = satislar
                .Where(s => s.Tarih >= baslangic && s.Tarih <= bitis)
                .ToList();

            dgvSatisRaporu.Rows.Clear();

            foreach (Satis satis in raporSatislari)
            {
                dgvSatisRaporu.Rows.Add(
                    satis.UrunAdi,
                    satis.Adet,
                    satis.BirimFiyat,
                    satis.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    satis.ToplamTutar
                );
            }

            decimal gunlukSatis = raporSatislari
                .Where(s => s.Tarih.Date == DateTime.Today)
                .Sum(s => s.ToplamTutar);

            int toplamSatis = raporSatislari.Count;

            decimal satisGeliri = raporSatislari.Sum(s => s.ToplamTutar);

            lblGunlukSatis.Text = gunlukSatis.ToString("C2");
            lblToplamSatis.Text = toplamSatis.ToString();
            lblSatisGeliri.Text = satisGeliri.ToString("C2");
        }


        private void btnSepettenSil_Click(object sender, EventArgs e)
        {
            if (dgvSatisSepet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sepetten silmek istediğiniz ürünü seçin!");
                return;
            }

            dgvSatisSepet.Rows.Remove(
                dgvSatisSepet.SelectedRows[0]
            );

            decimal genelToplam = 0;

            foreach (DataGridViewRow satir in dgvSatisSepet.Rows)
            {
                if (satir.IsNewRow) continue;

                genelToplam += Convert.ToDecimal(
                    satir.Cells["colSatisToplamTutar"].Value
                );
            }

            lblGenelToplam.Text = genelToplam.ToString("C2");
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();

            kaydet.Filter = "Excel Dosyası (*.csv)|*.csv";
            kaydet.FileName = "KantinRaporu.csv";

            if (kaydet.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter yazici = new StreamWriter(
                    kaydet.FileName, false, System.Text.Encoding.UTF8))
                {
                    yazici.WriteLine("ÜRÜN ADI;KATEGORİ;FİYAT;STOK");

                    foreach (Urun urun in urunler)
                    {
                        yazici.WriteLine(
                            $"{urun.UrunAdi};{urun.Kategori};{urun.Fiyat};{urun.Stok}");
                    }

                    yazici.WriteLine();
                    yazici.WriteLine("SATIŞLAR");
                    yazici.WriteLine("ÜRÜN ADI;ADET;BİRİM FİYAT;TOPLAM;TARİH");

                    foreach (Satis satis in satislar)
                    {
                        yazici.WriteLine(
                            $"{satis.UrunAdi};{satis.Adet};{satis.BirimFiyat};{satis.ToplamTutar};{satis.Tarih}");
                    }
                }

                MessageBox.Show("Veriler Excel dosyasına aktarıldı!");
            }
        }
    }
}


