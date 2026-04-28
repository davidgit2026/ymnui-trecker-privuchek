using HabitTracker.Core;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Formats.Nrbf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HabitTracker.App
{
    public partial class MainWindow : Window
    {
        MyDbContext database = new MyDbContext();
        private Window? dialog;
        public static Person? SelectedPerson;
        public MainWindow()
        {
            InitializeComponent();
            start();
        }
        public void start()
        {
            ListPersons.ItemsSource = database.Persons.ToList();
            if (database.Tag.Count() <= 0)
            {
                database.Tag.Add(new Tag { Name = "выполнено" });
                database.Tag.Add(new Tag { Name = "не выполнено" });
                database.SaveChanges();
            }
        }
        private void CloseDialog(object sender, RoutedEventArgs e)
        {
            dialog?.Close();
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                dialog?.Close();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Grid = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var textBlockUp = new TextBlock
            {
                Text = "имя какое?",
                FontSize = 14,
                Width = 120,
                TextAlignment = TextAlignment.Left,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 0, 0, 90)
            };
            var textBlockDown = new TextBlock
            {
                Text = "enter жмакай чтоб отправить",
                FontSize = 10.5,
                Width = 150,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.WrapWithOverflow,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 10)
            };
            var textBox = new TextBox
            {
                FontSize = 14,
                Width = 200,
                Height = 50,
                TextAlignment = TextAlignment.Left,
                Padding = new Thickness(5,10,0,0)
            };
            var button = new Button
            {
                Width = 22,
                Height = 22,
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 5, 120),
                Content = "X",
                FontSize = 15
            };
            Grid.Children.Add(textBlockUp);
            Grid.Children.Add(textBlockDown);
            Grid.Children.Add(textBox);
            Grid.Children.Add(button);

            dialog = new Window
            {
                WindowStyle = WindowStyle.None,
                Content = Grid,
                Width = 225,
                Height = 175,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            textBox.KeyDown += TextBox_KeyDown;
            button.Click += CloseDialog;
            dialog.ShowDialog();

            if (textBox.Text != null && textBox.Text != "")
            {
                database.Persons.Add(new Person { Name = textBox.Text, CreatedAt = DateTime.Now });
                database.SaveChanges();
                ListPersons.ItemsSource = database.Persons.ToList();
            }
        }
        private void GoToClick(object sender, MouseButtonEventArgs e)
        {
            var person = (Person)ListPersons.SelectedItem;
            if (person != null)
            {
                var window = new InfoWindow(person);
                window.Show();
                Application.Current.MainWindow.Close();
            }
        }
        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            Person selected = (Person)ListPersons.SelectedItem;
            if (selected != null)
            {
                database.Persons.Remove(selected);
                database.SaveChanges();
                ListPersons.ItemsSource = database.Persons.ToList();
            }
        }
    }
}