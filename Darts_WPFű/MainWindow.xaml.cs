using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http.Json;

namespace Darts_WPFű
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public String url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Darts)
            {
                Darts d = dataGrid.SelectedItem as Darts;
                kep.Source = new BitmapImage(new Uri(d.image_url));
                nev.Content = d.name;
            }
        }

        private async void Betoltes(object sender, RoutedEventArgs e)
        {
            LoadPlayer();
        }

        private void dataGrid_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
        private async void LoadPlayer()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts>>(url);
                dataGrid.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void uj(object sender, RoutedEventArgs e)
        {
            Darts ujjatekos = new Darts(-1, "Peter Stuart Wright", "1970-03-10", 2, "https://en.wikipedia.org/wiki/Peter_Wright_%28darts_player%29", "https://thumb.wikimedia.org/wikipedia/commons/thumb/0/08/Peter_Wright_2025.png/500px-Peter_Wright_2025.png?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail");
            var r = await client.PostAsJsonAsync(url, ujjatekos);
            LoadPlayer();
        }

        private async void Torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.DeleteAsync(url + $"/{d.id}");
                    LoadPlayer();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void Frissites(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}", d);
                    LoadPlayer();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
