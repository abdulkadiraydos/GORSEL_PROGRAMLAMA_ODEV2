namespace ÖDEV2.Pages;

public partial class VkiHesaplamaPage : ContentPage
{
    // BURDA VKİ HESAPLAMA SAYFASINI OLUŞTURUYORUZ
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        VkiGuncelle();
    }

    // BURDA KİLO VE BOY ÖLÇÜLERİ DEĞİŞTİĞİNDE ÇALIŞACAK OLAN METODU OLUŞTURUYORUZ
    private void OnOlcuDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiGuncelle();
    }

    // BURDA VKİ HESAPLAMASINI YAPAN METODU OLUŞTURUYORUZ
    private void VkiGuncelle()
    {
        double kiloKg = Math.Round(KiloDegerSlider.Value, 1);
        double boyCm = Math.Round(BoyDegerSlider.Value, 1);

        SecilenKiloLabel.Text = kiloKg.ToString("F1");
        SecilenBoyLabel.Text = boyCm.ToString("F1");

        if (boyCm <= 0 || kiloKg <= 0)
        {
            VkiSonucDegerLabel.Text = "VKİ: -";
            VkiKategoriLabel.Text = "Geçerli değerler seçiniz.";
            return;
        }

        double boyMetre = boyCm / 100.0;
        double vkiDegeri = kiloKg / (boyMetre * boyMetre);

        VkiSonucDegerLabel.Text = $"VKİ: {vkiDegeri:F2}";
        VkiKategoriLabel.Text = VkiDurumBelirle(vkiDegeri);
    }

    // BURDA VKİ DURUMUNU BELİRLEYEN METODU OLUŞTURUYORUZ
    private static string VkiDurumBelirle(double vki)
    {
        if (vki < 16) return "İleri Düzeyde Zayıf";
        if (vki < 17) return "Orta Düzeyde Zayıf";
        if (vki < 18.5) return "Hafif Düzeyde Zayıf";
        if (vki < 25) return "Normal Kilolu";
        if (vki < 30) return "Hafif Şiman / Fazla Kilolu";
        if (vki < 35) return "1. Derecede Obez";
        if (vki < 40) return "2. Derecede Obez";
        return "3. Derecede Obez / Morbid Obez";
    }
}