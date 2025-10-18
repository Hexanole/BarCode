using Firebase.Database;
using Firebase.Database.Query;
using ZXing.Net.Maui;
using System.Text;

namespace Barcode
{
    public partial class MainPage : ContentPage
    {


        private readonly FirebaseClient _firebaseClient;



        public MainPage()
        {
            try
            {
                Console.WriteLine("🚀 Avant InitializeComponent");
                InitializeComponent(); // c'est souvent ici que ça plante
                Console.WriteLine("✅ Après InitializeComponent");

                _firebaseClient = new FirebaseClient("https://guidsign-c2579-default-rtdb.europe-west1.firebasedatabase.app/");
                Console.WriteLine("✅ Firebase client initialisé");

                barcodeReader.Options = new BarcodeReaderOptions
                {
                    Formats = BarcodeFormat.QrCode,
                    AutoRotate = true,
                    Multiple = false
                };
                Console.WriteLine("✅ Options définies");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Exception dans Qrscore : " + ex.Message);
                throw;
            }
        }


        private async void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            var qrCode = e.Results?.FirstOrDefault()?.Value;
            if (string.IsNullOrEmpty(qrCode))
                return;

            string encodedUrl = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(qrCode));

            var result = await _firebaseClient
                .Child("valid_qrcodes")
                .Child(encodedUrl)
                .OnceSingleAsync<bool?>();

            bool isValid = result.HasValue && result.Value;

            await DisplayAlert("Résultat", isValid ? "✅ Autorisé" : "❌ Refusé", "OK");
        }
    }
}


