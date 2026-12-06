using System.Globalization;

namespace ÖDEV2.Pages;

public partial class KrediHesaplamaPage : ContentPage
{
    // BURDA KREDİ HESAPLAMA SAYFASINI OLUŞTURUYORUZ
    public KrediHesaplamaPage()
    {
        InitializeComponent();
        KrediTuruSecici.SelectedIndex = 0;
    }

    // BURDA VADE AYI DEĞİŞTİĞİNDE ÇALIŞACAK OLAN METODU OLUŞTURUYORUZ
    private void OnVadeAyDegisti(object? sender, ValueChangedEventArgs e)
    {
        int secilenAy = (int)Math.Round(e.NewValue);
        SecilenVadeLabel.Text = secilenAy.ToString();
    }

    // BURDA KREDİ HESAPLAMA BUTONUNA TIKLANDIĞINDA ÇALIŞACAK OLAN METODU OLUŞTURUYORUZ
    private async void OnKrediHesaplaClicked(object? sender, EventArgs e)
    {
        if (KrediTuruSecici.SelectedItem is null)
        {
            await DisplayAlertAsync("Eksik Seçim", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        string tutarMetni = (KrediTutariEntry.Text ?? string.Empty).Trim().Replace(',', '.');
        string faizMetni = (FaizOraniEntry.Text ?? string.Empty).Trim().Replace(',', '.');

        if (!double.TryParse(tutarMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out double anapara) || anapara <= 0)
        {
            await DisplayAlertAsync("Hatalı Giriş", "Lütfen sıfırdan büyük geçerli bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        if (!double.TryParse(faizMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out double yillikFaizOrani) || yillikFaizOrani < 0)
        {
            await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli bir yıllık faiz oranı giriniz.", "Tamam");
            return;
        }

        int vadeAy = (int)Math.Round(VadeAySlider.Value);
        string krediTuru = KrediTuruSecici.SelectedItem.ToString()!;

        // BURDA KREDİ TÜRLERİNE GÖRE KKDF VE BSMV ORANLARINI BELİRLİYORUZ
        (double kkdfOrani, double bsmvOrani) = krediTuru switch
        {
            "İhtiyaç Kredisi" => (0.15, 0.10),
            "Konut Kredisi" => (0.0, 0.0),
            "Taşıt Kredisi" => (0.15, 0.05),
            "Ticari Kredisi" => (0.0, 0.05),
            _ => (0.0, 0.0)
        };

        // BURDA AYLIK FAİZ, BRÜT FAİZ, AYLIK TAKSİT, TOPLAM ÖDEME VE TOPLAM FAİZ HESAPLAMALARINI YAPIYORUZ
        double aylikFaiz = yillikFaizOrani / 12.0;
        double brutFaiz = (aylikFaiz + (aylikFaiz * bsmvOrani) + (aylikFaiz * kkdfOrani)) / 100.0;

        double aylikTaksit;
        if (Math.Abs(brutFaiz) < 1e-12)
        {
            aylikTaksit = anapara / vadeAy;
        }
        else
        {
            double usluIfade = Math.Pow(1 + brutFaiz, vadeAy);
            aylikTaksit = ((usluIfade * brutFaiz) / (usluIfade - 1)) * anapara;
        }

        double toplamOdeme = aylikTaksit * vadeAy;
        double toplamFaiz = toplamOdeme - anapara;

        // BURDA KREDİ SONUÇLARINI LABEL İLE GÖSTERİYORUZ
        KrediSonucLabel.Text =
            $"Kredi Türü: {krediTuru}\n" +
            $"Aylık Taksit: {aylikTaksit:N2} TL\n" +
            $"Toplam Ödeme: {toplamOdeme:N2} TL\n" +
            $"Toplam Faiz: {toplamFaiz:N2} TL";
    }
}