using System.Windows;
using System.Windows.Controls;

namespace WpfApp7_3Shop
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            CartPanel.Children.Clear();
            
            if (MainWindow.cart.Count == 0)
            {
                TextBlock emptyText = new TextBlock();
                emptyText.Text = "Корзина пуста";
                emptyText.FontSize = 16;
                emptyText.Margin = new Thickness(0, 20, 0, 0);
                CartPanel.Children.Add(emptyText);
                TotalText.Text = "Итого: $0";
                return;
            }
            
            double total = 0;
            
            for (int i = 0; i < MainWindow.cart.Count; i++)
            {
                Grid itemGrid = new Grid();
                itemGrid.Margin = new Thickness(0, 5, 0, 5);
                
                ColumnDefinition col1 = new ColumnDefinition();
                col1.Width = new GridLength(1, GridUnitType.Star);
                ColumnDefinition col2 = new ColumnDefinition();
                col2.Width = new GridLength(80);
                
                itemGrid.ColumnDefinitions.Add(col1);
                itemGrid.ColumnDefinitions.Add(col2);
                
                string[] parts = MainWindow.cart[i].Split(';');
                string itemName = parts[0];
                string itemPrice = parts[1];
                
                double price = double.Parse(itemPrice.Replace("$", ""));
                total += price;
                
                TextBlock itemText = new TextBlock();
                itemText.Text = itemName + " - " + itemPrice;
                itemText.FontSize = 14;
                itemText.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(itemText, 0);
                
                Button deleteBtn = new Button();
                deleteBtn.Content = "Удалить";
                deleteBtn.Tag = i;
                deleteBtn.Click += DeleteItem_Click;
                Grid.SetColumn(deleteBtn, 1);
                
                itemGrid.Children.Add(itemText);
                itemGrid.Children.Add(deleteBtn);
                
                CartPanel.Children.Add(itemGrid);
            }
            
            TotalText.Text = "Итого: $" + total;
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int index = (int)btn.Tag;
            MainWindow.cart.RemoveAt(index);
            LoadCart();
        }
    }
}
