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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string url = "https://darts.sulla.hu/darts";
        HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private async void LoadPlayers()
        {
            try
            {
                var date = await client.GetFromJsonAsync<List<Darts>>(url);
                dataGrid.ItemsSource = date;
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void kijeloles(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                Darts d = (Darts)dataGrid.SelectedItem;
                kep.Source = new BitmapImage(new Uri(d.image_url));
                nev.Content = d.name;
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Darts ujjatekos = new Darts(-1, "Mikulás", "2007.07.12", 0, "https://i.scdn.co/image/ab67616d0000b273c81a0b7fdd86fab5db9310fc", "https://i.scdn.co/image/ab67616d0000b273c81a0b7fdd86fab5db9310fc");
                var r = await client.PostAsJsonAsync(url, ujjatekos);
                MessageBox.Show(r.RequestMessage.ToString());
            }
            catch(OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadPlayers();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is Darts)
                {
                    Darts d = (Darts)dataGrid.SelectedItem;
                    var r = client.DeleteAsync(url + "/" + d.id);
                    MessageBox.Show(r.Result.RequestMessage.ToString());
                }
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadPlayers();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is Darts)
                {
                    Darts d = (Darts)dataGrid.SelectedItem;
                    d.name = "Szerkesztett név";
                    var r = client.PutAsJsonAsync(url + "/" + d.id, d);
                    MessageBox.Show(r.Result.RequestMessage.ToString());
                }
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadPlayers();
        }
    }
}