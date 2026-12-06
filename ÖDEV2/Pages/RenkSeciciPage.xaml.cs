namespace ÖDEV2.Pages;

public partial class RenkSeciciPage : ContentPage
{
    private readonly Random _rastgeleUretici = new();
    private string _seciliRenkKodu = "#808080";
    // BURDA RENK SEÇİCİ SAYFASINI OLUŞTURUYORUZ
    public RenkSeciciPage()
    {
        InitializeComponent();
        ArkaPlanRenginiGuncelle();
    }

    
    private void OnRenkSliderDegisti(object sender, ValueChangedEventArgs e)
    {
        ArkaPlanRenginiGuncelle();
    }

    // BURDA ARKA PLAN RENGİNİ GÜNCELLEYEN METODU OLUŞTURUYORUZ
    private void ArkaPlanRenginiGuncelle()
    {
        int r = (int)Math.Round(KirmiziSlider.Value);
        int g = (int)Math.Round(YesilSlider.Value);
        int b = (int)Math.Round(MaviSlider.Value);

        KirmiziDegerLabel.Text = r.ToString();
        YesilDegerLabel.Text = g.ToString();
        MaviDegerLabel.Text = b.ToString();

        _seciliRenkKodu = $"#{r:X2}{g:X2}{b:X2}";
        HexRenkKoduLabel.Text = _seciliRenkKodu;

        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    // BURDA KOPYALA BUTONUNA TIKLANDIĞINDA ÇALIŞACAK OLAN METODU OLUŞTURUYORUZ
    private async void OnKopyalaButonClicked(object sender, EventArgs e)
    {
        try
        {
            string renk_kodu = _seciliRenkKodu;
            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlertAsync("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
           await DisplayAlertAsync("Hata", $"Kopyalama işlemi başarısız oldu: {ex.Message}", "OK");
        }
    }

    // BURDA RASTGELE RENK ÜRETEN BUTONUNA TIKLANDIĞINDA ÇALIŞACAK OLAN METODU OLUŞTURUYORUZ
    private void OnRastgeleRenkButonClicked(object sender, EventArgs e)
    {
        KirmiziSlider.Value = _rastgeleUretici.Next(0, 256);
        YesilSlider.Value = _rastgeleUretici.Next(0, 256);
        MaviSlider.Value = _rastgeleUretici.Next(0, 256);
        ArkaPlanRenginiGuncelle();
    }
}