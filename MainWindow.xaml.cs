using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfApp7_3Shop
{
    public partial class MainWindow : Window
    {
        public static List<string> cart = new List<string>();
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            string tag = button.Tag.ToString();
            string[] parts = tag.Split(';');
            string itemName = parts[0];
            string itemPrice = parts[1];
            
            cart.Add(itemName + ";$" + itemPrice);
        }

        private void OpenCart_Click(object sender, RoutedEventArgs e)
        {
            Window1 cartWindow = new Window1();
            cartWindow.Show();
        }
    }
}
