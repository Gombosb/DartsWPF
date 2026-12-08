using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DartsWPF
{
    //"id": 1,
    //"name": "Phil Taylor",
    //"birth_date": "1960-08-10",
    //"world_ch_won": 16,
    //"profile_url": "https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)",
    //"image_url": "https://www.sulla.hu/Phil_Taylor.jpg"
    public class Player()
    {
        public int id { get; set; }
        public String name{ get; set; }
        public String birth_date { get; set; }
        public int world_ch_won { get; set; }
        public String profile_url { get; set; }
        public String image_url { get; set; }
    }
        

    public partial class MainWindow : Window
    {
        private readonly string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async void LoadPlayers()
        {
            try
            {
                jatekosok = await client.GetFromJsonAsync < List > Player >> (url);
                dataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading players: {ex.Message}");
            }
        }
    }
}