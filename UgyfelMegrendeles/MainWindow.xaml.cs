using MySql.Data.MySqlClient;
using System.Data;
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

namespace UgyfelMegrendeles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string kapcsolatString = "server=localhost;user=root;database=shop;password=;";
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        private void Betoltes()
        {
            try
            {
                using var kapcsolat = new MySqlConnection(kapcsolatString);
                kapcsolat.Open();

                string sql = @"SELECT
                    customers.Name AS Vevő, orders.Product AS Termék, orders.Quantity AS Mennyiség, orders.OrderDate AS Dátum,
                    CASE
                    WHEN orders.Delivered = TRUE THEN 'Igen' ELSE 'Nem' 
                    END AS Kiszállítva
                    FROM customers JOIN orders ON customers.Id = orders.CustomerId ORDER BY customers.Name;";

                using var adapter = new MySqlDataAdapter(sql, kapcsolat);
                var tabla = new DataTable();
                adapter.Fill(tabla);
                dataGridProjektek.ItemsSource = tabla.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt:\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NewOrder(object sender, RoutedEventArgs e)
        {
            var ablak = new UjRendelesAblak(kapcsolatString);
            ablak.Owner = this;
            ablak.ShowDialog();
            Betoltes();
        }
    }
}