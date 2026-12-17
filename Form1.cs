using ClosedXML.Excel;
using System.Globalization;

namespace PersonelBildirimiHazirlama
{
    public partial class Form1 : Form
    {
        private string? _oncekiAyDosya;
        private string? _simdikiAyDosya;

        public Form1()
        {
            InitializeComponent();
        }

        private class PersonelKaydi
        {
            public string Anahtar { get; set; } = ""; // TC Kimlik No veya Ad Soyad
            public string AdSoyad { get; set; } = "";
            public decimal BrutTahakkuk { get; set; }
            public decimal EleGecen { get; set; }
        }

        private void btnOncekiAy_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Önceki Ay Bordro Dosyasını Seçin",
                Filter = "Excel Dosyaları (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|Tüm Dosyalar (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _oncekiAyDosya = ofd.FileName;
                lblOncekiAy.Text = Path.GetFileName(_oncekiAyDosya);
                lblOncekiAy.ForeColor = Color.DarkGreen;
            }
        }

        private void btnSimdikiAy_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Şimdiki Ay Bordro Dosyasını Seçin",
                Filter = "Excel Dosyaları (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|Tüm Dosyalar (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _simdikiAyDosya = ofd.FileName;
                lblSimdikiAy.Text = Path.GetFileName(_simdikiAyDosya);
                lblSimdikiAy.ForeColor = Color.DarkGreen;
            }
        }

        private void btnRaporHazirla_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_oncekiAyDosya) || string.IsNullOrWhiteSpace(_simdikiAyDosya))
            {
                MessageBox.Show("Lütfen önce 'Önceki Ay' ve 'Şimdiki Ay' Excel dosyalarını seçin.",
                    "Eksik Dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sablonYolu = Path.Combine(AppContext.BaseDirectory, "personel bildirimi.xlsx");
            if (!File.Exists(sablonYolu))
            {
                MessageBox.Show($"Şablon dosyası bulunamadı:\n{sablonYolu}",
                    "Şablon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var oncekiListe = BordroOku(_oncekiAyDosya);
                var simdikiListe = BordroOku(_simdikiAyDosya);

                // Karşılaştırma
                var simdikiAnahtarlar = simdikiListe.Select(x => x.Anahtar).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var oncekiAnahtarlar = oncekiListe.Select(x => x.Anahtar).ToHashSet(StringComparer.OrdinalIgnoreCase);

                var cikanlar = oncekiListe
                    .Where(p => !simdikiAnahtarlar.Contains(p.Anahtar))
                    .OrderBy(p => p.AdSoyad)
                    .ToList();

                var girenler = simdikiListe
                    .Where(p => !oncekiAnahtarlar.Contains(p.Anahtar))
                    .OrderBy(p => p.AdSoyad)
                    .ToList();

                // Toplamlar
                int oncekiSayi = oncekiListe.Count;
                decimal oncekiBrut = oncekiListe.Sum(x => x.BrutTahakkuk);
                decimal oncekiNet = oncekiListe.Sum(x => x.EleGecen);

                int simdikiSayi = simdikiListe.Count;
                decimal simdikiBrut = simdikiListe.Sum(x => x.BrutTahakkuk);
                decimal simdikiNet = simdikiListe.Sum(x => x.EleGecen);

                decimal girenBrut = girenler.Sum(x => x.BrutTahakkuk);
                decimal girenNet = girenler.Sum(x => x.EleGecen);

                using var sfd = new SaveFileDialog
                {
                    Title = "Personel Bildirimi Raporunu Kaydet",
                    Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                    FileName = $"Personel_Bildirimi_{DateTime.Now:yyyy_MM}.xlsx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                using (var wb = new XLWorkbook(sablonYolu))
                {
                    var ws = wb.Worksheet("CsEmployeeNoticeReport");

                    // Dönem bilgisi (O5: Ay, O6: Yıl)
                    ws.Cell("O5").Value = DateTime.Now.Month;
                    ws.Cell("O6").Value = DateTime.Now.Year;

                    // Geçen Ay Personel Sayısı, Tahakkuk Toplamı, Ele Geçen Toplamı
                    ws.Cell("F8").Value = oncekiSayi;
                    ws.Cell("J8").Value = oncekiBrut;
                    ws.Cell("O8").Value = oncekiNet;

                    // Bu Ay İçinde Giren
                    ws.Cell("F9").Value = girenler.Count;
                    ws.Cell("J9").Value = girenBrut;
                    ws.Cell("O9").Value = girenNet;

                    // Bu Ay İçinde Çıkan
                    ws.Cell("F10").Value = cikanlar.Count;
                    ws.Cell("J10").Value = "-";
                    ws.Cell("O10").Value = "-";

                    // Ödeme Yapılacak Personel (Şimdiki Ay)
                    ws.Cell("F11").Value = simdikiSayi;
                    ws.Cell("J11").Value = simdikiBrut;
                    ws.Cell("O11").Value = simdikiNet;

                    // Göreve Başlayan Personel Bilgileri (18. satırdan itibaren)
                    int girenBaslangicSatir = 18;
                    if (girenler.Count > 1)
                    {
                        ws.Row(girenBaslangicSatir).InsertRowsBelow(girenler.Count - 1);
                    }
                    for (int i = 0; i < girenler.Count; i++)
                    {
                        int r = girenBaslangicSatir + i;
                        ws.Cell(r, 1).Value = i + 1;
                        ws.Range(r, 2, r, 20).Merge();
                        ws.Cell(r, 2).Value = girenler[i].AdSoyad;
                    }

                    // Görevden Ayrılan Personel Bilgileri
                    int eklenenGirenSatir = Math.Max(0, girenler.Count - 1);
                    int eklenenCikanSatir = Math.Max(0, cikanlar.Count - 1);
                    int cikanBaslangicSatir = 21 + eklenenGirenSatir;

                    if (cikanlar.Count > 1)
                    {
                        ws.Row(cikanBaslangicSatir).InsertRowsBelow(cikanlar.Count - 1);
                    }
                    for (int i = 0; i < cikanlar.Count; i++)
                    {
                        int r = cikanBaslangicSatir + i;
                        ws.Cell(r, 1).Value = i + 1;
                        ws.Range(r, 2, r, 20).Merge();
                        ws.Cell(r, 2).Value = cikanlar[i].AdSoyad;
                    }

                    // İmza / Görevli Bilgileri (Şablonda E25, H26, N26)
                    int toplamKayma = eklenenGirenSatir + eklenenCikanSatir;

                    if (!string.IsNullOrWhiteSpace(txtDuzenleyen.Text))
                        ws.Cell(25 + toplamKayma, 5).Value = txtDuzenleyen.Text.Trim(); // E25

                    if (!string.IsNullOrWhiteSpace(txtGerceklestirme.Text))
                        ws.Cell(26 + toplamKayma, 8).Value = txtGerceklestirme.Text.Trim(); // H26

                    if (!string.IsNullOrWhiteSpace(txtHarcamaYetkilisi.Text))
                        ws.Cell(26 + toplamKayma, 14).Value = txtHarcamaYetkilisi.Text.Trim(); // N26

                    // Tarih damgasını güncelle
                    ws.Cell(36 + toplamKayma, 17).Value = DateTime.Now;

                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show(
                    $"Rapor başarıyla oluşturuldu!\n\n" +
                    $"• Önceki Ay Personel: {oncekiSayi}\n" +
                    $"• Şimdiki Ay Personel: {simdikiSayi}\n" +
                    $"• Bu Ay Giren: {girenler.Count}\n" +
                    $"• Bu Ay Çıkan: {cikanlar.Count}",
                    "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem sırasında hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<PersonelKaydi> BordroOku(string dosyaYolu)
        {
            var sonuc = new List<PersonelKaydi>();
            using var wb = new XLWorkbook(dosyaYolu);
            var ws = wb.Worksheets.First();

            int sonSatir = ws.LastRowUsed()?.RowNumber() ?? 0;
            int sonSutun = ws.LastColumnUsed()?.ColumnNumber() ?? 0;

            int baslikSatiri = -1;
            int tcCol = -1, adSoyadCol = -1, adCol = -1, soyadCol = -1, brutCol = -1, netCol = -1;

            for (int r = 1; r <= Math.Min(sonSatir, 20); r++)
            {
                for (int c = 1; c <= sonSutun; c++)
                {
                    string h = NormalizeText(ws.Cell(r, c).GetString());
                    if (string.IsNullOrEmpty(h)) continue;

                    if (tcCol == -1 && (h.Contains("TC") || h.Contains("KIMLIK"))) tcCol = c;
                    if (adSoyadCol == -1 && (h.Contains("ADISOYADI") || h.Contains("ADSOYAD"))) adSoyadCol = c;
                    if (adCol == -1 && (h == "ADI" || h == "AD")) adCol = c;
                    if (soyadCol == -1 && (h == "SOYADI" || h == "SOYAD")) soyadCol = c;
                    if (brutCol == -1 && (h.Contains("BRUT") || h.Contains("TAHAKKUK"))) brutCol = c;
                    if (netCol == -1 && (h.Contains("ELEGECEN") || h.Contains("NETODENEN") || h.Contains("NETTUTAR"))) netCol = c;
                }

                if ((adSoyadCol != -1 || (adCol != -1 && soyadCol != -1) || tcCol != -1) && (brutCol != -1 || netCol != -1))
                {
                    baslikSatiri = r;
                    break;
                }
            }

            if (baslikSatiri == -1)
                throw new Exception($"'{Path.GetFileName(dosyaYolu)}' dosyasında uygun başlık satırı (Ad Soyad/TC, Brüt/Tahakkuk, Ele Geçen) bulunamadı.");

            for (int r = baslikSatiri + 1; r <= sonSatir; r++)
            {
                string adSoyad = "";
                if (adSoyadCol != -1)
                    adSoyad = ws.Cell(r, adSoyadCol).GetString().Trim();
                else if (adCol != -1 && soyadCol != -1)
                    adSoyad = $"{ws.Cell(r, adCol).GetString().Trim()} {ws.Cell(r, soyadCol).GetString().Trim()}".Trim();

                string tc = tcCol != -1 ? ws.Cell(r, tcCol).GetString().Trim() : "";

                if (string.IsNullOrWhiteSpace(adSoyad) && string.IsNullOrWhiteSpace(tc))
                    continue;

                string ust = NormalizeText(adSoyad);
                if (ust.Contains("TOPLAM") || ust.Contains("GENELTOPLAM"))
                    continue;

                decimal brut = brutCol != -1 ? ToDecimal(ws.Cell(r, brutCol)) : 0;
                decimal net = netCol != -1 ? ToDecimal(ws.Cell(r, netCol)) : 0;

                string anahtar = !string.IsNullOrWhiteSpace(tc) ? tc : ust;
                sonuc.Add(new PersonelKaydi
                {
                    Anahtar = anahtar,
                    AdSoyad = adSoyad,
                    BrutTahakkuk = brut,
                    EleGecen = net
                });
            }

            return sonuc
                .GroupBy(x => x.Anahtar, StringComparer.OrdinalIgnoreCase)
                .Select(g => new PersonelKaydi
                {
                    Anahtar = g.Key,
                    AdSoyad = g.First().AdSoyad,
                    BrutTahakkuk = g.Sum(x => x.BrutTahakkuk),
                    EleGecen = g.Sum(x => x.EleGecen)
                })
                .ToList();
        }

        private static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            return text.ToUpper(new CultureInfo("tr-TR"))
                .Replace("İ", "I").Replace("Ş", "S").Replace("Ğ", "G")
                .Replace("Ü", "U").Replace("Ö", "O").Replace("Ç", "C")
                .Replace(" ", "").Replace(".", "").Replace("_", "").Replace("-", "");
        }

        private static decimal ToDecimal(IXLCell cell)
        {
            if (cell.TryGetValue(out double d)) return Convert.ToDecimal(d);
            string s = cell.GetString().Trim().Replace("₺", "").Replace("TL", "").Trim();
            if (decimal.TryParse(s, NumberStyles.Any, new CultureInfo("tr-TR"), out decimal trVal)) return trVal;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal invVal)) return invVal;
            return 0;
        }
    }
}
