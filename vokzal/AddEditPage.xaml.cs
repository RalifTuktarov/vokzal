using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.Linq;

namespace vokzal
{
    public partial class AddEditPage : Page
    {
        private Poezda _poezd;
        public AddEditPage(Poezda poezd)
        {
            InitializeComponent();
            _poezd = poezd ?? new Poezda();
            DataContext = _poezd;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_poezd.Nazvanie_poezda)) errors.AppendLine("Укажите название");
            if (string.IsNullOrWhiteSpace(_poezd.Tip_poezda)) errors.AppendLine("Укажите тип");
            if (_poezd.Kolichestvo_vagonov <= 0) errors.AppendLine("Кол-во вагонов должно быть > 0");
            if (string.IsNullOrWhiteSpace(_poezd.Marshrut)) errors.AppendLine("Укажите маршрут");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var context = vokzalEntities1.GetContext();
            if (_poezd.Kod_poezda == 0)
                context.Poezda.Add(_poezd);

            try
            {
                context.SaveChanges();
                MessageBox.Show("Сохранено!");
                Manager.MainFrame.GoBack();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == true)
            {
                _poezd.Image = dialog.FileName;
                ImgPreview.Source = new BitmapImage(new Uri(dialog.FileName));
            }
        }


        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить поезд?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var ctx = vokzalEntities1.GetContext();
                    var toDel = ctx.Poezda.First(p => p.Kod_poezda == _poezd.Kod_poezda);
                    ctx.Poezda.Remove(toDel);
                    ctx.SaveChanges();
                    Manager.MainFrame.GoBack();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }
    }
}