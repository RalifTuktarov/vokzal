using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace vokzal
{
    public partial class poezd_page : Page
    {
        private List<Poezda> _allPoezda;

        public poezd_page()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _allPoezda = vokzalEntities1.GetContext().Poezda.ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allPoezda.AsEnumerable();

            // Поиск по названию
            string search = TBoxSearch.Text.ToLower().Trim();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(p => p.Nazvanie_poezda.ToLower().Contains(search));

            // Фильтр по типу
            var selectedType = ComboType.SelectedItem as ComboBoxItem;
            if (selectedType?.Tag is string type && !string.IsNullOrEmpty(type))
                filtered = filtered.Where(p => p.Tip_poezda == type);

            // Сортировка
            var selectedSort = ComboSort.SelectedItem as ComboBoxItem;
            if (selectedSort?.Tag is string sortTag)
            {
                switch (sortTag)
                {
                    case "name-asc":
                        filtered = filtered.OrderBy(p => p.Nazvanie_poezda);
                        break;
                    case "name-desc":
                        filtered = filtered.OrderByDescending(p => p.Nazvanie_poezda);
                        break;
                    case "vagons-asc":
                        filtered = filtered.OrderBy(p => p.Kolichestvo_vagonov);
                        break;
                    case "vagons-desc":
                        filtered = filtered.OrderByDescending(p => p.Kolichestvo_vagonov);
                        break;
                    case "year-asc":
                        filtered = filtered.OrderBy(p => p.God_vypuska);
                        break;
                    case "year-desc":
                        filtered = filtered.OrderByDescending(p => p.God_vypuska);
                        break;
                }
            }

            var result = filtered.ToList();
            PoezdListView.ItemsSource = result;
            CountTextBlock.Text = $"Всего записей: {result.Count}";
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var poezd = (sender as Button).DataContext as Poezda;
            Manager.MainFrame.Navigate(new AddEditPage(poezd));
        }
    }
}