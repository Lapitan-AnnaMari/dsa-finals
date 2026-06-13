using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace MidtermExam
{
    public partial class MainWindow : Window
    {
        public List<Shopping> shoppings { get; }
        public List<Cartzz> cartz { get; set; }

        public class Cartzz
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }

        public class Shopping
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();

            cartz = new List<Cartzz>();

            shoppings = new List<Shopping>
            {
                new Shopping { Id = 1, Name = "Diamond", Description = "Ultra-mega hard stone", Price = 750},
                new Shopping { Id = 2, Name = "Sword", Description = "Antigravity strong", Price = 1980}
            };
            this.DataContext = this;
        }

        private void ApplySortingAndFiltering()
        {
            string keyword = SearchTextBox != null ? SearchTextBox.Text.Trim() : "";
            int sortIndex = SortFilterComboBox != null ? SortFilterComboBox.SelectedIndex : 0;
            if (Itemz?.ItemsSource != null)
            {
                ICollectionView view = CollectionViewSource.GetDefaultView(Itemz.ItemsSource);

                view.Filter = item =>
                {
                    if (item is Shopping shoppingItem)
                    {
                        if (string.IsNullOrWhiteSpace(keyword)) return true;
                        bool matchesName = shoppingItem.Name != null && shoppingItem.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                        bool matchesId = shoppingItem.Id.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                        return matchesName || matchesId;
                    }
                    return true;
                };

                view.SortDescriptions.Clear();
                if (sortIndex == 0) view.SortDescriptions.Add(new SortDescription("Id", ListSortDirection.Ascending));
                else if (sortIndex == 1) view.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));

                view.Refresh();
            }

            if (Cart?.ItemsSource != null)
            {
                ICollectionView viewCart = CollectionViewSource.GetDefaultView(Cart.ItemsSource);

                viewCart.Filter = item =>
                {
                    if (item is Cartzz cartItem)
                    {
                        if (string.IsNullOrWhiteSpace(keyword)) return true;
                        bool matchesName = cartItem.Name != null && cartItem.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                        bool matchesId = cartItem.Id.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                        return matchesName || matchesId;
                    }
                    return true;
                };

                viewCart.SortDescriptions.Clear();
                if (sortIndex == 0) viewCart.SortDescriptions.Add(new SortDescription("Id", ListSortDirection.Ascending));
                else if (sortIndex == 1) viewCart.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));

                viewCart.Refresh();
            }
        }

        private void SortFilterComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ApplySortingAndFiltering();
        }

        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplySortingAndFiltering();
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(NameInput.Text) &&
                    !string.IsNullOrWhiteSpace(DescriptionInput.Text) &&
                    !string.IsNullOrWhiteSpace(PriceInput.Text))
                {
                    if (MessageBox.Show($"Are you sure you want to add {NameInput.Text}?", "Confirm Addition", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        shoppings.Add(new Shopping
                        {
                            Id = int.Parse(IdInput.Text),
                            Name = NameInput.Text,
                            Description = DescriptionInput.Text,
                            Price = decimal.Parse(PriceInput.Text)
                        });

                        ApplySortingAndFiltering();

                        IdInput.Text = "";
                        NameInput.Text = "";
                        DescriptionInput.Text = "";
                        PriceInput.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all fields correctly");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please fill in all fields correctly");
            }
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Shopping selectedMenu = Itemz.SelectedItem as Shopping;
                if (selectedMenu != null)
                {
                    if (MessageBox.Show($"Are you sure you want to remove {selectedMenu.Name}?", "Confirm Removal", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        if (cartz.Exists(c => c.Id == selectedMenu.Id))
                        {
                            MessageBox.Show("Cannot remove item because it is currently in the cart.");
                            return;
                        }
                        else
                        {
                            shoppings.Remove(selectedMenu);
                            ApplySortingAndFiltering();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to remove");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while trying to remove the item: " + ex.Message);
            }
        }

        private void AddToCartClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cart.SelectedItem != null && Itemz.SelectedItem == null)
                {
                    MessageBox.Show("Please select an item from the Available Items list, not the Shopping Cart");
                    return;
                }

                Shopping selectedItem = Itemz.SelectedItem as Shopping;

                if (selectedItem != null)
                {
                    if (MessageBox.Show($"Are you sure you want to add {selectedItem.Name} to the cart?", "Confirm Addition", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        Cartzz newItemForCart = new Cartzz
                        {
                            Id = selectedItem.Id,
                            Name = selectedItem.Name,
                            Description = selectedItem.Description,
                            Price = selectedItem.Price
                        };

                        cartz.Add(newItemForCart);
                        ApplySortingAndFiltering();
                        Itemz.SelectedItem = null;
                    }
                    else
                    {
                        MessageBox.Show("Item was not added to the cart.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item from the shop to add to your cart!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while trying to add the item to the cart: " + ex.Message);
            }
        }

        private void Itemz_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (Itemz.SelectedItem != null)
            {
                Cart.SelectedItem = null;
            }
        }

        private void Cart_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (Cart.SelectedItem != null)
            {
                Itemz.SelectedItem = null;
            }
        }

        private void ClearClick(object sender, RoutedEventArgs e)
        {
            IdInput.Text = "";
            NameInput.Text = "";
            DescriptionInput.Text = "";
            PriceInput.Text = "";
        }

        private void RemoveFromCartClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cart.SelectedItem is Cartzz selectedCartItem)
                {
                    if (MessageBox.Show($"Are you sure you want to remove {selectedCartItem.Name} from the cart?", "Confirm Removal", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        cartz.Remove(selectedCartItem);
                        ApplySortingAndFiltering();
                    }
                }
                else { MessageBox.Show("Please select an item from the cart to remove!"); }
            }
            catch (Exception ex) { MessageBox.Show("An error occurred while trying to remove the item from the cart: " + ex.Message); }
        }
    }
}