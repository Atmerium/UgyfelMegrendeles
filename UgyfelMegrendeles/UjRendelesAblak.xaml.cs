using MySql.Data.MySqlClient;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace UgyfelMegrendeles
{
    /// <summary>
    /// Interaction logic for UjRendelesAblak.xaml
    /// </summary>
    public partial class UjRendelesAblak : Window
    {
        private string connection = "";
        public UjRendelesAblak(string kapcsolatString)
        {
            InitializeComponent();
            connection = kapcsolatString;
            Betoltes();
        }

        private void Betoltes()
        {

            using var kapcsolat = new MySqlConnection(connection);
            kapcsolat.Open();
            try
            {
                string customerLekerdezes = "SELECT Id, Name FROM customers WHERE IsActive = true";
                var customerAdapter = new MySqlDataAdapter(customerLekerdezes, connection);
                var customerTabla = new DataTable();
                customerAdapter.Fill(customerTabla);
                comboCustomer.ItemsSource = customerTabla.DefaultView;
                kapcsolat.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt:\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            int quantity;
            if (comboCustomer.SelectedValue == null || Product.Text.ToString() == "" || Quantity.Text.ToString() == "" || Date.SelectedDate == null )
            {
                
                    MessageBox.Show("Minden mezőt ki kell tölteni!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
                    
            }


            if (!int.TryParse(Quantity.Text.ToString(), out quantity))
            {
                MessageBox.Show("Rossza a formátum!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int customerId = Convert.ToInt32(comboCustomer.SelectedValue);
            string product = Product.Text.ToString();
            int mennyiseg = quantity;
            DateTime date = Date.SelectedDate.Value;
            int check = Delivered.IsChecked ?? false ? 1 : 0;

            try
            {
                using var kapcsolat = new MySqlConnection(connection);
                kapcsolat.Open();

                string parancs = "INSERT INTO orders(CustomerId, Product, Quantity, OrderDate, Delivered)" +
                "VALUES(@customer, @product, @quantity, @date, @delivered)";
                using var cmd = new MySqlCommand(parancs, kapcsolat);
                cmd.Parameters.AddWithValue("@customer", customerId);
                cmd.Parameters.AddWithValue("@product", product);
                cmd.Parameters.AddWithValue("@quantity", mennyiseg);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@delivered", check);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Sikeres hozzáadást", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt\n:" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }



        }
    }
}
