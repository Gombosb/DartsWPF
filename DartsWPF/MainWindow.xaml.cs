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
    public class Player
    {

        public int id { get; set; }
        public String name { get; set; }
        public String birth_date { get; set; }
        public int world_ch_won { get; set; }
        public String profile_url { get; set; }
        public String image_url { get; set; }

        public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
    public partial class MainWindow : Window
    {
        private readonly string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        List<Player> jatekosok = new List<Player>();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async void LoadPlayers()
        {
            try
            {
                jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                dataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Kivalasztas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Player)
            {
                Player p = dataGrid.SelectedItem as Player;
                kep.Source = new BitmapImage(new Uri(p.image_url));
                //nev.Content = p.name;
            }
        }

        private void Hozzaadas(object sender, RoutedEventArgs e)
        {
            if (nev.Text != "" && szul.Text != "" && vilag.Text != "" && profil.Text != "" && kepurl.Text != "")
            {
                Player uj = new Player(0, nev.Text, szul.Text, int.Parse(vilag.Text), profil.Text, kepurl.Text);
                var response = client.PostAsJsonAsync(url, uj).Result;
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Sikeres hozzáadás!");
                    LoadPlayers();
                }
                else
                {
                    MessageBox.Show("Hiba történt a hozzáadás során!");
                }
            }
            else
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!");
            }
        }
        private void Torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Player)
            {
                try
                {
                    Player p = dataGrid.SelectedItem as Player;
                    var response = client.DeleteAsync(url + "/" + p.id).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sikeres törlés!");
                        LoadPlayers();
                    }
                    else
                    {
                        MessageBox.Show("Hiba történt a törlés során!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Player)
            {
                Player p = dataGrid.SelectedItem as Player;
                if (nev.Text != "" && szul.Text != "" && vilag.Text != "" && profil.Text != "" && kepurl.Text != "")
                {
                    Player modositott = new Player(p.id, nev.Text, szul.Text, int.Parse(vilag.Text), profil.Text, kepurl.Text);
                    var response = client.PutAsJsonAsync(url + "/" + p.id, modositott).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sikeres módosítás!");
                        LoadPlayers();
                    }
                    else
                    {
                        MessageBox.Show("Hiba történt a módosítás során!");
                    }
                }
                else
                {
                    MessageBox.Show("Minden mezőt ki kell tölteni!");
                }
            }
        }
    }
}

