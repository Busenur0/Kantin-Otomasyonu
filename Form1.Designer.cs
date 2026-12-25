
namespace KantinOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            btnSatış = new Button();
            btnStok = new Button();
            btnAnaSayfa = new Button();
            btnRapor = new Button();
            dgvUrunler = new DataGridView();
            colUrunID = new DataGridViewTextBoxColumn();
            ColUrunAdi = new DataGridViewTextBoxColumn();
            ColKategori = new DataGridViewTextBoxColumn();
            ColfFyat = new DataGridViewTextBoxColumn();
            ColStok = new DataGridViewTextBoxColumn();
            lblUrunListesi = new Label();
            grpUrunEkle = new GroupBox();
            btnUrunEkleYeni = new Button();
            btnUrunEkle = new Button();
            txtStok = new TextBox();
            txtFiyat = new TextBox();
            txtKategori = new TextBox();
            txtUrunAdi = new TextBox();
            lblStok = new Label();
            lblFiyat = new Label();
            lblKategori = new Label();
            lblUrunAdi = new Label();
            pnlMenu = new Panel();
            btnUrun = new Button();
            lblBaşlık = new Label();
            pnlUrunYonetimi = new Panel();
            btnUrunGuncelle = new Button();
            btnUrunAra = new Button();
            txtUrunAra = new TextBox();
            btnUrunSil = new Button();
            pnlStok = new Panel();
            lblKritikUyari = new Label();
            lblKritikUyariBaslik = new Label();
            btnStokGuncelle = new Button();
            nudYeniStok = new NumericUpDown();
            lblStokMiktar = new Label();
            dgvStok = new DataGridView();
            colStokUrunAdi = new DataGridViewTextBoxColumn();
            colStokKategori = new DataGridViewTextBoxColumn();
            colMevcutStok = new DataGridViewTextBoxColumn();
            colKritikSeviye = new DataGridViewTextBoxColumn();
            colStokDurumu = new DataGridViewTextBoxColumn();
            lblStokBaslik = new Label();
            pnlRaporlar = new Panel();
            dtpBitis = new DateTimePicker();
            dtpBaslangic = new DateTimePicker();
            lblBitisTarihi = new Label();
            lblBaslangicTarihi = new Label();
            btnRaporGoruntule = new Button();
            dgvSatisRaporu = new DataGridView();
            colRaporUrun = new DataGridViewTextBoxColumn();
            colRaporAdet = new DataGridViewTextBoxColumn();
            colRaporFiyat = new DataGridViewTextBoxColumn();
            colRaporTarih = new DataGridViewTextBoxColumn();
            colRaporTutar = new DataGridViewTextBoxColumn();
            pnlSatisGeliri = new Panel();
            lblSatısGeliriBaslik = new Label();
            lblSatisGeliri = new Label();
            pnlToplamSatis = new Panel();
            lblToplamSatis = new Label();
            lblToplamSatısBaslik = new Label();
            pnlGunlukSatis = new Panel();
            lblGunlukSatis = new Label();
            lblGunlukBaslik = new Label();
            lblRaporBaslik = new Label();
            pnlAnaSayfa = new Panel();
            btnExcelAktar = new Button();
            lblSonSatislar = new Label();
            pnlToplamGelir = new Panel();
            lblAnaToplamGelir = new Label();
            label9 = new Label();
            pnlKritikStok = new Panel();
            lblAnaKritikStok = new Label();
            label10 = new Label();
            pnlToplamUrun = new Panel();
            lblToplamUrun = new Label();
            label7 = new Label();
            pnlAnaGunlukSatis = new Panel();
            lblAnaGunlukSatis = new Label();
            label8 = new Label();
            lblAnaSayfaBaslik = new Label();
            dgvAnaSonSatislar = new DataGridView();
            colAnaUrunAdi = new DataGridViewTextBoxColumn();
            colAnaAdet = new DataGridViewTextBoxColumn();
            colAnaTarih = new DataGridViewTextBoxColumn();
            colAnaTutar = new DataGridViewTextBoxColumn();
            pnlSatis = new Panel();
            btnSepettenSil = new Button();
            lblGenelToplam = new Label();
            lblToplamBaslik = new Label();
            dgvSatisSepet = new DataGridView();
            colSatisUrunAdi = new DataGridViewTextBoxColumn();
            colSatisBirimFiyat = new DataGridViewTextBoxColumn();
            colSatisMiktar = new DataGridViewTextBoxColumn();
            colSatisToplamTutar = new DataGridViewTextBoxColumn();
            nudSatisMiktar = new NumericUpDown();
            lblMiktar = new Label();
            cmbSatisUrun = new ComboBox();
            lblUrunSec = new Label();
            lblSatisBaslik = new Label();
            btnSepeteEkle = new Button();
            btnSatisTamamla = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            grpUrunEkle.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlUrunYonetimi.SuspendLayout();
            pnlStok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudYeniStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            pnlRaporlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatisRaporu).BeginInit();
            pnlSatisGeliri.SuspendLayout();
            pnlToplamSatis.SuspendLayout();
            pnlGunlukSatis.SuspendLayout();
            pnlAnaSayfa.SuspendLayout();
            pnlToplamGelir.SuspendLayout();
            pnlKritikStok.SuspendLayout();
            pnlToplamUrun.SuspendLayout();
            pnlAnaGunlukSatis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAnaSonSatislar).BeginInit();
            pnlSatis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatisSepet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSatisMiktar).BeginInit();
            SuspendLayout();
            // 
            // btnSatış
            // 
            btnSatış.BackColor = Color.SteelBlue;
            btnSatış.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSatış.ForeColor = Color.White;
            btnSatış.Location = new Point(31, 171);
            btnSatış.Name = "btnSatış";
            btnSatış.Size = new Size(163, 44);
            btnSatış.TabIndex = 1;
            btnSatış.Text = "ŞATIŞ İŞLEMLERİ";
            btnSatış.UseVisualStyleBackColor = false;
            btnSatış.Click += btnSatış_Click;
            // 
            // btnStok
            // 
            btnStok.BackColor = Color.SteelBlue;
            btnStok.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnStok.ForeColor = Color.White;
            btnStok.Location = new Point(27, 417);
            btnStok.Name = "btnStok";
            btnStok.Size = new Size(163, 39);
            btnStok.TabIndex = 2;
            btnStok.Text = "STOK TAKİBİ";
            btnStok.UseVisualStyleBackColor = false;
            btnStok.Click += btnStok_Click;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.BackColor = Color.SteelBlue;
            btnAnaSayfa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAnaSayfa.ForeColor = Color.White;
            btnAnaSayfa.Location = new Point(31, 93);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(159, 35);
            btnAnaSayfa.TabIndex = 4;
            btnAnaSayfa.Text = "ANA SAYFA";
            btnAnaSayfa.UseVisualStyleBackColor = false;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // btnRapor
            // 
            btnRapor.BackColor = Color.SteelBlue;
            btnRapor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRapor.ForeColor = Color.White;
            btnRapor.Location = new Point(27, 341);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new Size(163, 36);
            btnRapor.TabIndex = 5;
            btnRapor.Text = "RAPORLAR";
            btnRapor.UseVisualStyleBackColor = false;
            btnRapor.Click += btnRapor_Click;
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToResizeRows = false;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.BackgroundColor = Color.White;
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle19.BackColor = Color.FromArgb(25, 43, 73);
            dataGridViewCellStyle19.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle19.ForeColor = Color.White;
            dataGridViewCellStyle19.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle19.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
            dgvUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Columns.AddRange(new DataGridViewColumn[] { colUrunID, ColUrunAdi, ColKategori, ColfFyat, ColStok });
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = SystemColors.Window;
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle20.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle20.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.False;
            dgvUrunler.DefaultCellStyle = dataGridViewCellStyle20;
            dgvUrunler.Location = new Point(370, 84);
            dgvUrunler.MultiSelect = false;
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = SystemColors.Control;
            dataGridViewCellStyle21.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle21.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
            dgvUrunler.RowHeadersDefaultCellStyle = dataGridViewCellStyle21;
            dgvUrunler.RowHeadersVisible = false;
            dgvUrunler.RowHeadersWidth = 51;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(428, 467);
            dgvUrunler.TabIndex = 6;
            dgvUrunler.CellContentClick += dgvUrunler_CellContentClick;
            // 
            // colUrunID
            // 
            colUrunID.HeaderText = "Ürün ID";
            colUrunID.MinimumWidth = 6;
            colUrunID.Name = "colUrunID";
            colUrunID.ReadOnly = true;
            // 
            // ColUrunAdi
            // 
            ColUrunAdi.HeaderText = "Ürün Adı";
            ColUrunAdi.MinimumWidth = 6;
            ColUrunAdi.Name = "ColUrunAdi";
            ColUrunAdi.ReadOnly = true;
            // 
            // ColKategori
            // 
            ColKategori.HeaderText = "Kategori";
            ColKategori.MinimumWidth = 6;
            ColKategori.Name = "ColKategori";
            ColKategori.ReadOnly = true;
            // 
            // ColfFyat
            // 
            ColfFyat.HeaderText = "Fiyat(TL)";
            ColfFyat.MinimumWidth = 6;
            ColfFyat.Name = "ColfFyat";
            ColfFyat.ReadOnly = true;
            // 
            // ColStok
            // 
            ColStok.HeaderText = "Stok Miktarı";
            ColStok.MinimumWidth = 6;
            ColStok.Name = "ColStok";
            ColStok.ReadOnly = true;
            // 
            // lblUrunListesi
            // 
            lblUrunListesi.AutoSize = true;
            lblUrunListesi.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUrunListesi.Location = new Point(517, 2);
            lblUrunListesi.Name = "lblUrunListesi";
            lblUrunListesi.Size = new Size(164, 31);
            lblUrunListesi.TabIndex = 7;
            lblUrunListesi.Text = "ÜRÜN LİSTESİ";
            // 
            // grpUrunEkle
            // 
            grpUrunEkle.Controls.Add(btnUrunEkleYeni);
            grpUrunEkle.Controls.Add(btnUrunEkle);
            grpUrunEkle.Controls.Add(txtStok);
            grpUrunEkle.Controls.Add(txtFiyat);
            grpUrunEkle.Controls.Add(txtKategori);
            grpUrunEkle.Controls.Add(txtUrunAdi);
            grpUrunEkle.Controls.Add(lblStok);
            grpUrunEkle.Controls.Add(lblFiyat);
            grpUrunEkle.Controls.Add(lblKategori);
            grpUrunEkle.Controls.Add(lblUrunAdi);
            grpUrunEkle.Location = new Point(3, 424);
            grpUrunEkle.Name = "grpUrunEkle";
            grpUrunEkle.Size = new Size(321, 258);
            grpUrunEkle.TabIndex = 8;
            grpUrunEkle.TabStop = false;
            grpUrunEkle.Text = "YENİ ÜRÜN EKLE";
            // 
            // btnUrunEkleYeni
            // 
            btnUrunEkleYeni.BackColor = Color.FromArgb(52, 127, 193);
            btnUrunEkleYeni.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunEkleYeni.ForeColor = Color.White;
            btnUrunEkleYeni.Location = new Point(130, 180);
            btnUrunEkleYeni.Name = "btnUrunEkleYeni";
            btnUrunEkleYeni.Size = new Size(130, 38);
            btnUrunEkleYeni.TabIndex = 10;
            btnUrunEkleYeni.Text = "ÜRÜN EKLE";
            btnUrunEkleYeni.UseVisualStyleBackColor = false;
            btnUrunEkleYeni.Click += btnUrunEkleYeni_Click;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.BackColor = Color.SteelBlue;
            btnUrunEkle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunEkle.ForeColor = Color.White;
            btnUrunEkle.Location = new Point(393, 193);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(130, 35);
            btnUrunEkle.TabIndex = 9;
            btnUrunEkle.Text = "ÜRÜN EKLE";
            btnUrunEkle.UseVisualStyleBackColor = false;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(130, 135);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(130, 27);
            txtStok.TabIndex = 12;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(130, 100);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(130, 27);
            txtFiyat.TabIndex = 11;
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(130, 65);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(130, 27);
            txtKategori.TabIndex = 10;
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(130, 30);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(130, 27);
            txtUrunAdi.TabIndex = 9;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(6, 137);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(91, 20);
            lblStok.TabIndex = 3;
            lblStok.Text = "Stok Miktarı:";
            lblStok.Click += lblStok_Click;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(6, 100);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(68, 20);
            lblFiyat.TabIndex = 2;
            lblFiyat.Text = "Fiyat(TL):";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(7, 65);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(69, 20);
            lblKategori.TabIndex = 1;
            lblKategori.Text = "Kategori:";
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(7, 33);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(70, 20);
            lblUrunAdi.TabIndex = 0;
            lblUrunAdi.Text = "Ürün Adı:";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(25, 43, 73);
            pnlMenu.Controls.Add(btnAnaSayfa);
            pnlMenu.Controls.Add(btnSatış);
            pnlMenu.Controls.Add(btnUrun);
            pnlMenu.Controls.Add(btnStok);
            pnlMenu.Controls.Add(btnRapor);
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(281, 703);
            pnlMenu.TabIndex = 9;
            pnlMenu.Paint += pnlMenu_Paint;
            // 
            // btnUrun
            // 
            btnUrun.BackColor = Color.SteelBlue;
            btnUrun.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrun.ForeColor = Color.White;
            btnUrun.Location = new Point(27, 256);
            btnUrun.Name = "btnUrun";
            btnUrun.Size = new Size(163, 43);
            btnUrun.TabIndex = 3;
            btnUrun.Text = "ÜRÜN YÖNETİMİ";
            btnUrun.UseVisualStyleBackColor = false;
            btnUrun.Click += btnUrun_Click;
            // 
            // lblBaşlık
            // 
            lblBaşlık.BackColor = Color.White;
            lblBaşlık.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaşlık.ForeColor = Color.Black;
            lblBaşlık.Location = new Point(0, 0);
            lblBaşlık.Name = "lblBaşlık";
            lblBaşlık.Size = new Size(343, 46);
            lblBaşlık.TabIndex = 9;
            lblBaşlık.Text = "Kantin Otomasyonu";
            lblBaşlık.Click += lblBaşlık_Click_2;
            // 
            // pnlUrunYonetimi
            // 
            pnlUrunYonetimi.Controls.Add(btnUrunGuncelle);
            pnlUrunYonetimi.Controls.Add(btnUrunAra);
            pnlUrunYonetimi.Controls.Add(txtUrunAra);
            pnlUrunYonetimi.Controls.Add(grpUrunEkle);
            pnlUrunYonetimi.Controls.Add(lblUrunListesi);
            pnlUrunYonetimi.Controls.Add(dgvUrunler);
            pnlUrunYonetimi.Controls.Add(btnUrunSil);
            pnlUrunYonetimi.Location = new Point(281, 0);
            pnlUrunYonetimi.Name = "pnlUrunYonetimi";
            pnlUrunYonetimi.Size = new Size(870, 701);
            pnlUrunYonetimi.TabIndex = 10;
            pnlUrunYonetimi.Paint += pnlUrunYonetimi_Paint;
            // 
            // btnUrunGuncelle
            // 
            btnUrunGuncelle.BackColor = Color.SteelBlue;
            btnUrunGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunGuncelle.ForeColor = Color.White;
            btnUrunGuncelle.Location = new Point(435, 625);
            btnUrunGuncelle.Name = "btnUrunGuncelle";
            btnUrunGuncelle.Size = new Size(140, 40);
            btnUrunGuncelle.TabIndex = 11;
            btnUrunGuncelle.Text = "ÜRÜN GÜNCELLE";
            btnUrunGuncelle.UseVisualStyleBackColor = false;
            btnUrunGuncelle.Click += btnUrunGuncelle_Click;
            // 
            // btnUrunAra
            // 
            btnUrunAra.BackColor = Color.SteelBlue;
            btnUrunAra.ForeColor = Color.White;
            btnUrunAra.Location = new Point(728, 36);
            btnUrunAra.Name = "btnUrunAra";
            btnUrunAra.Size = new Size(94, 29);
            btnUrunAra.TabIndex = 10;
            btnUrunAra.Text = "ARA";
            btnUrunAra.UseVisualStyleBackColor = false;
            btnUrunAra.Click += btnUrunAra_Click;
            // 
            // txtUrunAra
            // 
            txtUrunAra.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUrunAra.Location = new Point(472, 37);
            txtUrunAra.Name = "txtUrunAra";
            txtUrunAra.PlaceholderText = "Ürün adı ara...";
            txtUrunAra.Size = new Size(250, 30);
            txtUrunAra.TabIndex = 9;
            // 
            // btnUrunSil
            // 
            btnUrunSil.BackColor = Color.IndianRed;
            btnUrunSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunSil.ForeColor = Color.White;
            btnUrunSil.Location = new Point(640, 627);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(120, 40);
            btnUrunSil.TabIndex = 12;
            btnUrunSil.Text = "ÜRÜN SİL";
            btnUrunSil.UseVisualStyleBackColor = false;
            btnUrunSil.Click += btnUrunSil_Click;
            // 
            // pnlStok
            // 
            pnlStok.BorderStyle = BorderStyle.FixedSingle;
            pnlStok.Controls.Add(lblKritikUyari);
            pnlStok.Controls.Add(lblKritikUyariBaslik);
            pnlStok.Controls.Add(btnStokGuncelle);
            pnlStok.Controls.Add(nudYeniStok);
            pnlStok.Controls.Add(lblStokMiktar);
            pnlStok.Controls.Add(dgvStok);
            pnlStok.Controls.Add(lblStokBaslik);
            pnlStok.Location = new Point(281, 0);
            pnlStok.Name = "pnlStok";
            pnlStok.Size = new Size(873, 701);
            pnlStok.TabIndex = 11;
            pnlStok.Paint += pnlStok_Paint;
            // 
            // lblKritikUyari
            // 
            lblKritikUyari.AutoSize = true;
            lblKritikUyari.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKritikUyari.ForeColor = Color.DarkRed;
            lblKritikUyari.Location = new Point(40, 558);
            lblKritikUyari.Name = "lblKritikUyari";
            lblKritikUyari.Size = new Size(329, 23);
            lblKritikUyari.TabIndex = 6;
            lblKritikUyari.Text = "Kritik stoktaki ürünler burada gösterilecek.";
            // 
            // lblKritikUyariBaslik
            // 
            lblKritikUyariBaslik.AutoSize = true;
            lblKritikUyariBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKritikUyariBaslik.ForeColor = Color.DarkRed;
            lblKritikUyariBaslik.Location = new Point(43, 515);
            lblKritikUyariBaslik.Name = "lblKritikUyariBaslik";
            lblKritikUyariBaslik.Size = new Size(211, 28);
            lblKritikUyariBaslik.TabIndex = 5;
            lblKritikUyariBaslik.Text = "KRİTİK STOK UYARISI";
            // 
            // btnStokGuncelle
            // 
            btnStokGuncelle.BackColor = Color.SteelBlue;
            btnStokGuncelle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnStokGuncelle.ForeColor = Color.White;
            btnStokGuncelle.Location = new Point(671, 410);
            btnStokGuncelle.Name = "btnStokGuncelle";
            btnStokGuncelle.Size = new Size(150, 40);
            btnStokGuncelle.TabIndex = 4;
            btnStokGuncelle.Text = "STOK GÜNCELLE";
            btnStokGuncelle.UseVisualStyleBackColor = false;
            btnStokGuncelle.Click += btnStokGuncelle_Click;
            // 
            // nudYeniStok
            // 
            nudYeniStok.Location = new Point(231, 419);
            nudYeniStok.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudYeniStok.Name = "nudYeniStok";
            nudYeniStok.Size = new Size(417, 27);
            nudYeniStok.TabIndex = 3;
            // 
            // lblStokMiktar
            // 
            lblStokMiktar.AutoSize = true;
            lblStokMiktar.Location = new Point(92, 423);
            lblStokMiktar.Name = "lblStokMiktar";
            lblStokMiktar.Size = new Size(119, 20);
            lblStokMiktar.TabIndex = 2;
            lblStokMiktar.Text = "Yeni Stok Miktarı";
            // 
            // dgvStok
            // 
            dgvStok.AllowUserToAddRows = false;
            dgvStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStok.BackgroundColor = Color.White;
            dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStok.Columns.AddRange(new DataGridViewColumn[] { colStokUrunAdi, colStokKategori, colMevcutStok, colKritikSeviye, colStokDurumu });
            dgvStok.Location = new Point(92, 70);
            dgvStok.Name = "dgvStok";
            dgvStok.RowHeadersVisible = false;
            dgvStok.RowHeadersWidth = 51;
            dgvStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStok.Size = new Size(709, 303);
            dgvStok.TabIndex = 1;
            dgvStok.CellContentClick += dgvStok_CellContentClick;
            // 
            // colStokUrunAdi
            // 
            colStokUrunAdi.HeaderText = "Ürün Adı";
            colStokUrunAdi.MinimumWidth = 6;
            colStokUrunAdi.Name = "colStokUrunAdi";
            // 
            // colStokKategori
            // 
            colStokKategori.HeaderText = "Kategori";
            colStokKategori.MinimumWidth = 6;
            colStokKategori.Name = "colStokKategori";
            // 
            // colMevcutStok
            // 
            colMevcutStok.HeaderText = "Mevcut Stok";
            colMevcutStok.MinimumWidth = 6;
            colMevcutStok.Name = "colMevcutStok";
            // 
            // colKritikSeviye
            // 
            colKritikSeviye.HeaderText = "Kritik Stok Seviyesi";
            colKritikSeviye.MinimumWidth = 6;
            colKritikSeviye.Name = "colKritikSeviye";
            // 
            // colStokDurumu
            // 
            colStokDurumu.HeaderText = "Stok Durumu";
            colStokDurumu.MinimumWidth = 6;
            colStokDurumu.Name = "colStokDurumu";
            // 
            // lblStokBaslik
            // 
            lblStokBaslik.AutoSize = true;
            lblStokBaslik.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStokBaslik.ForeColor = Color.Black;
            lblStokBaslik.Location = new Point(334, 16);
            lblStokBaslik.Name = "lblStokBaslik";
            lblStokBaslik.Size = new Size(244, 38);
            lblStokBaslik.TabIndex = 0;
            lblStokBaslik.Text = "Stok Takip Ekranı";
            // 
            // pnlRaporlar
            // 
            pnlRaporlar.BorderStyle = BorderStyle.FixedSingle;
            pnlRaporlar.Controls.Add(dtpBitis);
            pnlRaporlar.Controls.Add(dtpBaslangic);
            pnlRaporlar.Controls.Add(lblBitisTarihi);
            pnlRaporlar.Controls.Add(lblBaslangicTarihi);
            pnlRaporlar.Controls.Add(btnRaporGoruntule);
            pnlRaporlar.Controls.Add(dgvSatisRaporu);
            pnlRaporlar.Controls.Add(pnlSatisGeliri);
            pnlRaporlar.Controls.Add(pnlToplamSatis);
            pnlRaporlar.Controls.Add(pnlGunlukSatis);
            pnlRaporlar.Controls.Add(lblRaporBaslik);
            pnlRaporlar.Location = new Point(281, 0);
            pnlRaporlar.Name = "pnlRaporlar";
            pnlRaporlar.Size = new Size(873, 702);
            pnlRaporlar.TabIndex = 10;
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(225, 291);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(250, 27);
            dtpBitis.TabIndex = 9;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(225, 243);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(250, 27);
            dtpBaslangic.TabIndex = 8;
            // 
            // lblBitisTarihi
            // 
            lblBitisTarihi.AutoSize = true;
            lblBitisTarihi.Location = new Point(22, 298);
            lblBitisTarihi.Name = "lblBitisTarihi";
            lblBitisTarihi.Size = new Size(76, 20);
            lblBitisTarihi.TabIndex = 7;
            lblBitisTarihi.Text = "Bitiş Tarihi";
            // 
            // lblBaslangicTarihi
            // 
            lblBaslangicTarihi.AutoSize = true;
            lblBaslangicTarihi.Location = new Point(22, 248);
            lblBaslangicTarihi.Name = "lblBaslangicTarihi";
            lblBaslangicTarihi.Size = new Size(114, 20);
            lblBaslangicTarihi.TabIndex = 6;
            lblBaslangicTarihi.Text = "Başlangıç Tarihi:";
            // 
            // btnRaporGoruntule
            // 
            btnRaporGoruntule.BackColor = Color.SteelBlue;
            btnRaporGoruntule.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRaporGoruntule.ForeColor = Color.White;
            btnRaporGoruntule.Location = new Point(457, 337);
            btnRaporGoruntule.Name = "btnRaporGoruntule";
            btnRaporGoruntule.Size = new Size(218, 40);
            btnRaporGoruntule.TabIndex = 5;
            btnRaporGoruntule.Text = "RAPORLARI GÖRÜNTÜLE";
            btnRaporGoruntule.UseVisualStyleBackColor = false;
            btnRaporGoruntule.Click += btnRaporGoruntule_Click;
            // 
            // dgvSatisRaporu
            // 
            dgvSatisRaporu.AllowUserToAddRows = false;
            dgvSatisRaporu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatisRaporu.BackgroundColor = Color.White;
            dgvSatisRaporu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatisRaporu.Columns.AddRange(new DataGridViewColumn[] { colRaporUrun, colRaporAdet, colRaporFiyat, colRaporTarih, colRaporTutar });
            dgvSatisRaporu.Location = new Point(34, 412);
            dgvSatisRaporu.Name = "dgvSatisRaporu";
            dgvSatisRaporu.RowHeadersVisible = false;
            dgvSatisRaporu.RowHeadersWidth = 51;
            dgvSatisRaporu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSatisRaporu.Size = new Size(773, 234);
            dgvSatisRaporu.TabIndex = 4;
            dgvSatisRaporu.CellContentClick += dgvSatisRaporu_CellContentClick;
            // 
            // colRaporUrun
            // 
            colRaporUrun.HeaderText = "Ürün Adı";
            colRaporUrun.MinimumWidth = 6;
            colRaporUrun.Name = "colRaporUrun";
            // 
            // colRaporAdet
            // 
            colRaporAdet.HeaderText = "Satış Adedi";
            colRaporAdet.MinimumWidth = 6;
            colRaporAdet.Name = "colRaporAdet";
            // 
            // colRaporFiyat
            // 
            colRaporFiyat.HeaderText = "Birim Fiyat";
            colRaporFiyat.MinimumWidth = 6;
            colRaporFiyat.Name = "colRaporFiyat";
            // 
            // colRaporTarih
            // 
            colRaporTarih.HeaderText = "Satış Tarihi";
            colRaporTarih.MinimumWidth = 6;
            colRaporTarih.Name = "colRaporTarih";
            // 
            // colRaporTutar
            // 
            colRaporTutar.HeaderText = "Toplam Tutar";
            colRaporTutar.MinimumWidth = 6;
            colRaporTutar.Name = "colRaporTutar";
            // 
            // pnlSatisGeliri
            // 
            pnlSatisGeliri.BackColor = SystemColors.ActiveCaption;
            pnlSatisGeliri.Controls.Add(lblSatısGeliriBaslik);
            pnlSatisGeliri.Controls.Add(lblSatisGeliri);
            pnlSatisGeliri.Location = new Point(568, 91);
            pnlSatisGeliri.Name = "pnlSatisGeliri";
            pnlSatisGeliri.Size = new Size(227, 116);
            pnlSatisGeliri.TabIndex = 3;
            // 
            // lblSatısGeliriBaslik
            // 
            lblSatısGeliriBaslik.AutoSize = true;
            lblSatısGeliriBaslik.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSatısGeliriBaslik.Location = new Point(50, 25);
            lblSatısGeliriBaslik.Name = "lblSatısGeliriBaslik";
            lblSatısGeliriBaslik.Size = new Size(123, 24);
            lblSatısGeliriBaslik.TabIndex = 1;
            lblSatısGeliriBaslik.Text = "SATIŞ GELİRİ";
            lblSatısGeliriBaslik.Click += label6_Click;
            // 
            // lblSatisGeliri
            // 
            lblSatisGeliri.AutoSize = true;
            lblSatisGeliri.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSatisGeliri.ForeColor = Color.MidnightBlue;
            lblSatisGeliri.Location = new Point(84, 57);
            lblSatisGeliri.Name = "lblSatisGeliri";
            lblSatisGeliri.Size = new Size(69, 23);
            lblSatisGeliri.TabIndex = 0;
            lblSatisGeliri.Text = "0,00 TL";
            // 
            // pnlToplamSatis
            // 
            pnlToplamSatis.BackColor = SystemColors.ActiveCaption;
            pnlToplamSatis.Controls.Add(lblToplamSatis);
            pnlToplamSatis.Controls.Add(lblToplamSatısBaslik);
            pnlToplamSatis.Location = new Point(280, 91);
            pnlToplamSatis.Name = "pnlToplamSatis";
            pnlToplamSatis.Size = new Size(250, 116);
            pnlToplamSatis.TabIndex = 2;
            // 
            // lblToplamSatis
            // 
            lblToplamSatis.AutoSize = true;
            lblToplamSatis.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamSatis.ForeColor = Color.MidnightBlue;
            lblToplamSatis.Location = new Point(109, 57);
            lblToplamSatis.Name = "lblToplamSatis";
            lblToplamSatis.Size = new Size(20, 23);
            lblToplamSatis.TabIndex = 1;
            lblToplamSatis.Text = "0";
            // 
            // lblToplamSatısBaslik
            // 
            lblToplamSatısBaslik.AutoSize = true;
            lblToplamSatısBaslik.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblToplamSatısBaslik.Location = new Point(51, 25);
            lblToplamSatısBaslik.Name = "lblToplamSatısBaslik";
            lblToplamSatısBaslik.Size = new Size(144, 24);
            lblToplamSatısBaslik.TabIndex = 0;
            lblToplamSatısBaslik.Text = "TOPLAM SATIŞ";
            // 
            // pnlGunlukSatis
            // 
            pnlGunlukSatis.BackColor = SystemColors.ActiveCaption;
            pnlGunlukSatis.Controls.Add(lblGunlukSatis);
            pnlGunlukSatis.Controls.Add(lblGunlukBaslik);
            pnlGunlukSatis.Location = new Point(22, 91);
            pnlGunlukSatis.Name = "pnlGunlukSatis";
            pnlGunlukSatis.Size = new Size(226, 116);
            pnlGunlukSatis.TabIndex = 1;
            // 
            // lblGunlukSatis
            // 
            lblGunlukSatis.AutoSize = true;
            lblGunlukSatis.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGunlukSatis.ForeColor = Color.MidnightBlue;
            lblGunlukSatis.Location = new Point(76, 57);
            lblGunlukSatis.Name = "lblGunlukSatis";
            lblGunlukSatis.Size = new Size(69, 23);
            lblGunlukSatis.TabIndex = 1;
            lblGunlukSatis.Text = "0,00 TL";
            // 
            // lblGunlukBaslik
            // 
            lblGunlukBaslik.AutoSize = true;
            lblGunlukBaslik.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGunlukBaslik.Location = new Point(37, 28);
            lblGunlukBaslik.Name = "lblGunlukBaslik";
            lblGunlukBaslik.Size = new Size(142, 24);
            lblGunlukBaslik.TabIndex = 0;
            lblGunlukBaslik.Text = "GÜNLÜK SATIŞ";
            // 
            // lblRaporBaslik
            // 
            lblRaporBaslik.AutoSize = true;
            lblRaporBaslik.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRaporBaslik.ForeColor = Color.Black;
            lblRaporBaslik.Location = new Point(292, 10);
            lblRaporBaslik.Name = "lblRaporBaslik";
            lblRaporBaslik.Size = new Size(256, 38);
            lblRaporBaslik.TabIndex = 0;
            lblRaporBaslik.Text = "SATIŞ RAPORLARI";
            // 
            // pnlAnaSayfa
            // 
            pnlAnaSayfa.Anchor = AnchorStyles.Left;
            pnlAnaSayfa.BorderStyle = BorderStyle.FixedSingle;
            pnlAnaSayfa.Controls.Add(btnExcelAktar);
            pnlAnaSayfa.Controls.Add(lblSonSatislar);
            pnlAnaSayfa.Controls.Add(pnlToplamGelir);
            pnlAnaSayfa.Controls.Add(pnlKritikStok);
            pnlAnaSayfa.Controls.Add(pnlToplamUrun);
            pnlAnaSayfa.Controls.Add(pnlAnaGunlukSatis);
            pnlAnaSayfa.Controls.Add(lblAnaSayfaBaslik);
            pnlAnaSayfa.Controls.Add(dgvAnaSonSatislar);
            pnlAnaSayfa.Location = new Point(281, 0);
            pnlAnaSayfa.Name = "pnlAnaSayfa";
            pnlAnaSayfa.Size = new Size(870, 704);
            pnlAnaSayfa.TabIndex = 7;
            pnlAnaSayfa.Visible = false;
            pnlAnaSayfa.Paint += pnlAnaSayfa_Paint;
            // 
            // btnExcelAktar
            // 
            btnExcelAktar.BackColor = Color.ForestGreen;
            btnExcelAktar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnExcelAktar.ForeColor = Color.White;
            btnExcelAktar.Location = new Point(530, 652);
            btnExcelAktar.Name = "btnExcelAktar";
            btnExcelAktar.Size = new Size(150, 40);
            btnExcelAktar.TabIndex = 10;
            btnExcelAktar.Text = "EXEL'E AKTAR";
            btnExcelAktar.UseVisualStyleBackColor = false;
            btnExcelAktar.Click += btnExcelAktar_Click;
            // 
            // lblSonSatislar
            // 
            lblSonSatislar.AutoSize = true;
            lblSonSatislar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSonSatislar.ForeColor = Color.DarkBlue;
            lblSonSatislar.Location = new Point(115, 373);
            lblSonSatislar.Name = "lblSonSatislar";
            lblSonSatislar.Size = new Size(150, 28);
            lblSonSatislar.TabIndex = 5;
            lblSonSatislar.Text = "SON SATIŞLAR";
            lblSonSatislar.Click += lblSonSatislar_Click;
            // 
            // pnlToplamGelir
            // 
            pnlToplamGelir.BackColor = Color.Moccasin;
            pnlToplamGelir.Controls.Add(lblAnaToplamGelir);
            pnlToplamGelir.Controls.Add(label9);
            pnlToplamGelir.Location = new Point(132, 216);
            pnlToplamGelir.Name = "pnlToplamGelir";
            pnlToplamGelir.Size = new Size(226, 116);
            pnlToplamGelir.TabIndex = 4;
            // 
            // lblAnaToplamGelir
            // 
            lblAnaToplamGelir.AutoSize = true;
            lblAnaToplamGelir.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnaToplamGelir.Location = new Point(49, 52);
            lblAnaToplamGelir.Name = "lblAnaToplamGelir";
            lblAnaToplamGelir.Size = new Size(135, 46);
            lblAnaToplamGelir.TabIndex = 1;
            lblAnaToplamGelir.Text = "0,00 TL";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(49, 29);
            label9.Name = "label9";
            label9.Size = new Size(130, 23);
            label9.TabIndex = 0;
            label9.Text = "TOPLAM GELİR";
            // 
            // pnlKritikStok
            // 
            pnlKritikStok.BackColor = Color.MediumOrchid;
            pnlKritikStok.Controls.Add(lblAnaKritikStok);
            pnlKritikStok.Controls.Add(label10);
            pnlKritikStok.Location = new Point(430, 216);
            pnlKritikStok.Name = "pnlKritikStok";
            pnlKritikStok.Size = new Size(236, 116);
            pnlKritikStok.TabIndex = 3;
            // 
            // lblAnaKritikStok
            // 
            lblAnaKritikStok.AutoSize = true;
            lblAnaKritikStok.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnaKritikStok.Location = new Point(100, 51);
            lblAnaKritikStok.Name = "lblAnaKritikStok";
            lblAnaKritikStok.Size = new Size(40, 46);
            lblAnaKritikStok.TabIndex = 1;
            lblAnaKritikStok.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(71, 21);
            label10.Name = "label10";
            label10.Size = new Size(111, 23);
            label10.TabIndex = 0;
            label10.Text = "KRİTİK STOK";
            // 
            // pnlToplamUrun
            // 
            pnlToplamUrun.BackColor = Color.SteelBlue;
            pnlToplamUrun.Controls.Add(lblToplamUrun);
            pnlToplamUrun.Controls.Add(label7);
            pnlToplamUrun.Location = new Point(132, 87);
            pnlToplamUrun.Name = "pnlToplamUrun";
            pnlToplamUrun.Size = new Size(226, 112);
            pnlToplamUrun.TabIndex = 2;
            // 
            // lblToplamUrun
            // 
            lblToplamUrun.AutoSize = true;
            lblToplamUrun.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamUrun.Location = new Point(93, 51);
            lblToplamUrun.Name = "lblToplamUrun";
            lblToplamUrun.Size = new Size(40, 46);
            lblToplamUrun.TabIndex = 1;
            lblToplamUrun.Text = "0";
            lblToplamUrun.Click += label11_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(49, 28);
            label7.Name = "label7";
            label7.Size = new Size(132, 23);
            label7.TabIndex = 0;
            label7.Text = "TOPLAM ÜRÜN";
            // 
            // pnlAnaGunlukSatis
            // 
            pnlAnaGunlukSatis.BackColor = Color.LightGreen;
            pnlAnaGunlukSatis.Controls.Add(lblAnaGunlukSatis);
            pnlAnaGunlukSatis.Controls.Add(label8);
            pnlAnaGunlukSatis.Location = new Point(430, 86);
            pnlAnaGunlukSatis.Name = "pnlAnaGunlukSatis";
            pnlAnaGunlukSatis.Size = new Size(236, 113);
            pnlAnaGunlukSatis.TabIndex = 1;
            // 
            // lblAnaGunlukSatis
            // 
            lblAnaGunlukSatis.AutoSize = true;
            lblAnaGunlukSatis.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnaGunlukSatis.Location = new Point(100, 51);
            lblAnaGunlukSatis.Name = "lblAnaGunlukSatis";
            lblAnaGunlukSatis.Size = new Size(40, 46);
            lblAnaGunlukSatis.TabIndex = 1;
            lblAnaGunlukSatis.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(54, 28);
            label8.Name = "label8";
            label8.Size = new Size(130, 23);
            label8.TabIndex = 0;
            label8.Text = "GÜNLÜK SATIŞ";
            // 
            // lblAnaSayfaBaslik
            // 
            lblAnaSayfaBaslik.AutoSize = true;
            lblAnaSayfaBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnaSayfaBaslik.ForeColor = Color.MidnightBlue;
            lblAnaSayfaBaslik.Location = new Point(138, 11);
            lblAnaSayfaBaslik.Name = "lblAnaSayfaBaslik";
            lblAnaSayfaBaslik.Size = new Size(548, 41);
            lblAnaSayfaBaslik.TabIndex = 0;
            lblAnaSayfaBaslik.Text = "KANTİN OTOMASYONU - ANA SAYFA";
            // 
            // dgvAnaSonSatislar
            // 
            dgvAnaSonSatislar.AllowUserToAddRows = false;
            dgvAnaSonSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnaSonSatislar.BackgroundColor = Color.White;
            dgvAnaSonSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnaSonSatislar.Columns.AddRange(new DataGridViewColumn[] { colAnaUrunAdi, colAnaAdet, colAnaTarih, colAnaTutar });
            dgvAnaSonSatislar.Location = new Point(117, 407);
            dgvAnaSonSatislar.Name = "dgvAnaSonSatislar";
            dgvAnaSonSatislar.ReadOnly = true;
            dgvAnaSonSatislar.RowHeadersVisible = false;
            dgvAnaSonSatislar.RowHeadersWidth = 51;
            dgvAnaSonSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnaSonSatislar.Size = new Size(563, 238);
            dgvAnaSonSatislar.TabIndex = 6;
            dgvAnaSonSatislar.CellContentClick += dgvAnaSonSatislar_CellContentClick;
            // 
            // colAnaUrunAdi
            // 
            colAnaUrunAdi.HeaderText = "Ürün Adı";
            colAnaUrunAdi.MinimumWidth = 6;
            colAnaUrunAdi.Name = "colAnaUrunAdi";
            colAnaUrunAdi.ReadOnly = true;
            // 
            // colAnaAdet
            // 
            colAnaAdet.HeaderText = "Satış Adedi";
            colAnaAdet.MinimumWidth = 6;
            colAnaAdet.Name = "colAnaAdet";
            colAnaAdet.ReadOnly = true;
            // 
            // colAnaTarih
            // 
            colAnaTarih.HeaderText = "Satış Tarihi";
            colAnaTarih.MinimumWidth = 6;
            colAnaTarih.Name = "colAnaTarih";
            colAnaTarih.ReadOnly = true;
            // 
            // colAnaTutar
            // 
            colAnaTutar.HeaderText = "TOPLAM TUTAR";
            colAnaTutar.MinimumWidth = 6;
            colAnaTutar.Name = "colAnaTutar";
            colAnaTutar.ReadOnly = true;
            // 
            // pnlSatis
            // 
            pnlSatis.BackColor = Color.Gainsboro;
            pnlSatis.BorderStyle = BorderStyle.FixedSingle;
            pnlSatis.Controls.Add(btnSepettenSil);
            pnlSatis.Controls.Add(lblGenelToplam);
            pnlSatis.Controls.Add(lblToplamBaslik);
            pnlSatis.Controls.Add(dgvSatisSepet);
            pnlSatis.Controls.Add(nudSatisMiktar);
            pnlSatis.Controls.Add(lblMiktar);
            pnlSatis.Controls.Add(cmbSatisUrun);
            pnlSatis.Controls.Add(lblUrunSec);
            pnlSatis.Controls.Add(lblSatisBaslik);
            pnlSatis.Controls.Add(btnSepeteEkle);
            pnlSatis.Controls.Add(btnSatisTamamla);
            pnlSatis.Location = new Point(281, 0);
            pnlSatis.Name = "pnlSatis";
            pnlSatis.Size = new Size(870, 705);
            pnlSatis.TabIndex = 13;
            // 
            // btnSepettenSil
            // 
            btnSepettenSil.BackColor = Color.IndianRed;
            btnSepettenSil.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnSepettenSil.ForeColor = Color.White;
            btnSepettenSil.Location = new Point(648, 105);
            btnSepettenSil.Name = "btnSepettenSil";
            btnSepettenSil.Size = new Size(122, 40);
            btnSepettenSil.TabIndex = 10;
            btnSepettenSil.Text = "SEPETTEN SİL";
            btnSepettenSil.UseVisualStyleBackColor = false;
            btnSepettenSil.Click += btnSepettenSil_Click;
            // 
            // lblGenelToplam
            // 
            lblGenelToplam.AutoSize = true;
            lblGenelToplam.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGenelToplam.ForeColor = Color.DarkGreen;
            lblGenelToplam.Location = new Point(631, 527);
            lblGenelToplam.Name = "lblGenelToplam";
            lblGenelToplam.Size = new Size(90, 31);
            lblGenelToplam.TabIndex = 7;
            lblGenelToplam.Text = "0,00 TL";
            lblGenelToplam.Click += lblGenelToplam_Click;
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.AutoSize = true;
            lblToplamBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamBaslik.ForeColor = Color.Black;
            lblToplamBaslik.Location = new Point(26, 519);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.Size = new Size(166, 28);
            lblToplamBaslik.TabIndex = 6;
            lblToplamBaslik.Text = "GENEL TOPLAM:";
            // 
            // dgvSatisSepet
            // 
            dgvSatisSepet.AllowUserToAddRows = false;
            dgvSatisSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatisSepet.BackgroundColor = Color.White;
            dgvSatisSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatisSepet.Columns.AddRange(new DataGridViewColumn[] { colSatisUrunAdi, colSatisBirimFiyat, colSatisMiktar, colSatisToplamTutar });
            dgvSatisSepet.Location = new Point(26, 188);
            dgvSatisSepet.Name = "dgvSatisSepet";
            dgvSatisSepet.RowHeadersVisible = false;
            dgvSatisSepet.RowHeadersWidth = 51;
            dgvSatisSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSatisSepet.Size = new Size(762, 319);
            dgvSatisSepet.TabIndex = 5;
            // 
            // colSatisUrunAdi
            // 
            colSatisUrunAdi.HeaderText = "Ürün Adı";
            colSatisUrunAdi.MinimumWidth = 6;
            colSatisUrunAdi.Name = "colSatisUrunAdi";
            // 
            // colSatisBirimFiyat
            // 
            colSatisBirimFiyat.HeaderText = "Birim Fiyat";
            colSatisBirimFiyat.MinimumWidth = 6;
            colSatisBirimFiyat.Name = "colSatisBirimFiyat";
            // 
            // colSatisMiktar
            // 
            colSatisMiktar.HeaderText = "Miktar";
            colSatisMiktar.MinimumWidth = 6;
            colSatisMiktar.Name = "colSatisMiktar";
            // 
            // colSatisToplamTutar
            // 
            colSatisToplamTutar.HeaderText = "Toplam Tutar";
            colSatisToplamTutar.MinimumWidth = 6;
            colSatisToplamTutar.Name = "colSatisToplamTutar";
            // 
            // nudSatisMiktar
            // 
            nudSatisMiktar.Location = new Point(124, 112);
            nudSatisMiktar.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSatisMiktar.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSatisMiktar.Name = "nudSatisMiktar";
            nudSatisMiktar.Size = new Size(100, 27);
            nudSatisMiktar.TabIndex = 4;
            nudSatisMiktar.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMiktar
            // 
            lblMiktar.AutoSize = true;
            lblMiktar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMiktar.Location = new Point(26, 112);
            lblMiktar.Name = "lblMiktar";
            lblMiktar.Size = new Size(70, 23);
            lblMiktar.TabIndex = 3;
            lblMiktar.Text = "Miktar:";
            // 
            // cmbSatisUrun
            // 
            cmbSatisUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSatisUrun.FormattingEnabled = true;
            cmbSatisUrun.Location = new Point(124, 71);
            cmbSatisUrun.Name = "cmbSatisUrun";
            cmbSatisUrun.Size = new Size(200, 28);
            cmbSatisUrun.TabIndex = 2;
            // 
            // lblUrunSec
            // 
            lblUrunSec.AutoSize = true;
            lblUrunSec.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUrunSec.Location = new Point(26, 71);
            lblUrunSec.Name = "lblUrunSec";
            lblUrunSec.Size = new Size(86, 23);
            lblUrunSec.TabIndex = 1;
            lblUrunSec.Text = "Ürün Seç:";
            // 
            // lblSatisBaslik
            // 
            lblSatisBaslik.AutoSize = true;
            lblSatisBaslik.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSatisBaslik.ForeColor = Color.Black;
            lblSatisBaslik.Location = new Point(292, 6);
            lblSatisBaslik.Name = "lblSatisBaslik";
            lblSatisBaslik.Size = new Size(237, 38);
            lblSatisBaslik.TabIndex = 0;
            lblSatisBaslik.Text = "SATIŞ İŞLEMLERİ";
            // 
            // btnSepeteEkle
            // 
            btnSepeteEkle.BackColor = Color.SteelBlue;
            btnSepeteEkle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnSepeteEkle.ForeColor = Color.White;
            btnSepeteEkle.Location = new Point(502, 105);
            btnSepeteEkle.Name = "btnSepeteEkle";
            btnSepeteEkle.Size = new Size(130, 40);
            btnSepeteEkle.TabIndex = 8;
            btnSepeteEkle.Text = "SEPETE EKLE";
            btnSepeteEkle.UseVisualStyleBackColor = false;
            btnSepeteEkle.Click += btnSepeteEkle_Click;
            // 
            // btnSatisTamamla
            // 
            btnSatisTamamla.BackColor = Color.ForestGreen;
            btnSatisTamamla.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSatisTamamla.ForeColor = Color.White;
            btnSatisTamamla.Location = new Point(592, 586);
            btnSatisTamamla.Name = "btnSatisTamamla";
            btnSatisTamamla.Size = new Size(188, 40);
            btnSatisTamamla.TabIndex = 9;
            btnSatisTamamla.Text = "SATIŞI TAMAMLA";
            btnSatisTamamla.UseVisualStyleBackColor = false;
            btnSatisTamamla.Click += btnSatisTamamla_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1156, 703);
            Controls.Add(lblBaşlık);
            Controls.Add(pnlMenu);
            Controls.Add(pnlAnaSayfa);
            Controls.Add(pnlUrunYonetimi);
            Controls.Add(pnlSatis);
            Controls.Add(pnlRaporlar);
            Controls.Add(pnlStok);
            Name = "Form1";
            Text = "Kantin Stok ve Satış Takip Sistemi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            grpUrunEkle.ResumeLayout(false);
            grpUrunEkle.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlUrunYonetimi.ResumeLayout(false);
            pnlUrunYonetimi.PerformLayout();
            pnlStok.ResumeLayout(false);
            pnlStok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudYeniStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            pnlRaporlar.ResumeLayout(false);
            pnlRaporlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatisRaporu).EndInit();
            pnlSatisGeliri.ResumeLayout(false);
            pnlSatisGeliri.PerformLayout();
            pnlToplamSatis.ResumeLayout(false);
            pnlToplamSatis.PerformLayout();
            pnlGunlukSatis.ResumeLayout(false);
            pnlGunlukSatis.PerformLayout();
            pnlAnaSayfa.ResumeLayout(false);
            pnlAnaSayfa.PerformLayout();
            pnlToplamGelir.ResumeLayout(false);
            pnlToplamGelir.PerformLayout();
            pnlKritikStok.ResumeLayout(false);
            pnlKritikStok.PerformLayout();
            pnlToplamUrun.ResumeLayout(false);
            pnlToplamUrun.PerformLayout();
            pnlAnaGunlukSatis.ResumeLayout(false);
            pnlAnaGunlukSatis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAnaSonSatislar).EndInit();
            pnlSatis.ResumeLayout(false);
            pnlSatis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatisSepet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSatisMiktar).EndInit();
            ResumeLayout(false);
        }

        private void btnStok_Click(object sender, EventArgs e)
        {
            SayfaGoster(pnlStok);
            StokListesiniGuncelle();
        }

#endregion
        private Button btnSatış;
        private Button btnStok;
        private Button btnAnaSayfa;
        private Button btnRapor;
        private DataGridView dgvUrunler;
        private Label lblUrunListesi;
        private DataGridViewTextBoxColumn colUrunID;
        private DataGridViewTextBoxColumn ColUrunAdi;
        private DataGridViewTextBoxColumn ColKategori;
        private DataGridViewTextBoxColumn ColfFyat;
        private DataGridViewTextBoxColumn ColStok;
        private GroupBox grpUrunEkle;
        private Label lblStok;
        private Label lblFiyat;
        private Label lblKategori;
        private Label lblUrunAdi;
        private TextBox txtUrunAdi;
        private TextBox txtStok;
        private TextBox txtFiyat;
        private TextBox txtKategori;
        private Button btnUrunEkle;
        private Panel pnlMenu;
        private Button btnUrunEkleYeni;
        private Panel pnlUrunYonetimi;
        private Label lblBaşlık;
        private TextBox txtUrunAra;
        private Button btnUrunAra;
        private Button btnUrunSil;
        private Button btnUrunGuncelle;
        private Panel pnlSatis;
        private Label lblSatisBaslik;
        private Label lblMiktar;
        private ComboBox cmbSatisUrun;
        private Label lblUrunSec;
        private DataGridView dgvSatisSepet;
        private NumericUpDown nudSatisMiktar;
        private DataGridViewTextBoxColumn colSatisUrunAdi;
        private DataGridViewTextBoxColumn colSatisBirimFiyat;
        private DataGridViewTextBoxColumn colSatisMiktar;
        private DataGridViewTextBoxColumn colSatisToplamTutar;
        private Label lblGenelToplam;
        private Label lblToplamBaslik;
        private Button btnSatisTamamla;
        private Button btnSepeteEkle;
        private Panel pnlRaporlar;
        private Label lblRaporBaslik;
        private Panel pnlSatisGeliri;
        private Label lblSatısGeliriBaslik;
        private Label lblSatisGeliri;
        private Panel pnlToplamSatis;
        private Label lblToplamSatis;
        private Label lblToplamSatısBaslik;
        private Panel pnlGunlukSatis;
        private Label lblGunlukSatis;
        private Label lblGunlukBaslik;
        private DataGridView dgvSatisRaporu;
        private DataGridViewTextBoxColumn colRaporUrun;
        private DataGridViewTextBoxColumn colRaporAdet;
        private DataGridViewTextBoxColumn colRaporFiyat;
        private DataGridViewTextBoxColumn colRaporTarih;
        private DataGridViewTextBoxColumn colRaporTutar;
        private Button btnRaporGoruntule;
        private DateTimePicker dtpBaslangic;
        private Label lblBitisTarihi;
        private Label lblBaslangicTarihi;
        private DateTimePicker dtpBitis;
        private Button btnExcelAktar;
        private Panel pnlStok;
        private Label lblStokBaslik;
        private DataGridView dgvStok;
        private DataGridViewTextBoxColumn colStokUrunAdi;
        private DataGridViewTextBoxColumn colStokKategori;
        private DataGridViewTextBoxColumn colMevcutStok;
        private DataGridViewTextBoxColumn colKritikSeviye;
        private DataGridViewTextBoxColumn colStokDurumu;
        private Label lblStokMiktar;
        private NumericUpDown nudYeniStok;
        private Button btnStokGuncelle;
        private Label lblKritikUyari;
        private Label lblKritikUyariBaslik;
        private Panel pnlAnaSayfa;
        private Label lblAnaSayfaBaslik;
        private Panel pnlToplamGelir;
        private Panel pnlKritikStok;
        private Panel pnlToplamUrun;
        private Panel pnlAnaGunlukSatis;
        private Label lblAnaToplamGelir;
        private Label label9;
        private Label lblAnaKritikStok;
        private Label label10;
        private Label lblToplamUrun;
        private Label label7;
        private Label lblAnaGunlukSatis;
        private Label label8;
        private Label lblSonSatislar;
        private DataGridView dgvAnaSonSatislar;
        private DataGridViewTextBoxColumn colAnaUrunAdi;
        private DataGridViewTextBoxColumn colAnaAdet;
        private DataGridViewTextBoxColumn colAnaTarih;
        private DataGridViewTextBoxColumn colAnaTutar;
        private Button btnUrun;
        private Button btnSepettenSil;
    }
}
