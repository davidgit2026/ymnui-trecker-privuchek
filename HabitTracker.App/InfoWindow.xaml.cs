using HabitTracker.Core;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;

namespace HabitTracker.App
{
    /// <summary>
    /// Логика взаимодействия для InfoWindow.xaml
    /// </summary>
    public partial class InfoWindow : Window
    {
        MyDbContext database = new MyDbContext();
        Person currentPerson;
        private Window? dialog;
        private Window? editDialog;
        public InfoWindow(Person person)
        {
            InitializeComponent();
            currentPerson = person;
            start();
        }
        public void start()
        {
            ListTasks.ItemsSource=database.Persons.ToList();
            ListTasks.ItemsSource = null;
            var allTasks = database.HabitTask.ToList();
            var userTasks = new List<HabitTask>();

            foreach (var task in allTasks)
            {
                if (task.PersonId == currentPerson.Id)
                {
                    userTasks.Add(task);
                }
            }
            ListTasks.ItemsSource = userTasks;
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
        private void CloseDialog2(object sender, RoutedEventArgs e)
        {
            editDialog?.Close();
        }
        private void TextBox_KeyDown2(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                editDialog?.Close();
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
                Text = "чё делать должен:",
                FontSize = 14,
                TextAlignment = TextAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(10, 0, 0, 0)
            };
            var textBox = new TextBox
            {
                FontSize = 14,
                Width = 500,
                Height = 150,
                VerticalAlignment = VerticalAlignment.Bottom,
                TextAlignment = TextAlignment.Left,
            };
            var button = new Button
            {
                Width = 22,
                Height = 22,
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 5, 160),
                Content = "X",
                FontSize = 15
            };
            Grid.Children.Add(textBlockUp);
            Grid.Children.Add(button);
            Grid.Children.Add(textBox);
            dialog = new Window
            {
                WindowStyle = WindowStyle.None,
                Content = Grid,
                Width = 500,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            textBox.KeyDown += TextBox_KeyDown;
            button.Click += CloseDialog;
            dialog.ShowDialog();

            if (textBox.Text != null && textBox.Text != "")
            {
                var Task = new HabitTask { PersonId = currentPerson.Id, Title = textBox.Text, IsCompleted = false, CreatedAt = DateTime.Now, Tags = database.Tag.Find(1) };

                database.HabitTask.Add(Task);
                database.SaveChanges();
                var allTasks = database.HabitTask.ToList();
                var userTasks = new List<HabitTask>();

                foreach (var task in allTasks)
                {
                    if (task.PersonId == currentPerson.Id)
                    {
                        userTasks.Add(task);
                    }
                }
                ListTasks.ItemsSource = userTasks;
            }
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            HabitTask selected = (HabitTask)ListTasks.SelectedItem;
            if (selected != null)
            {
                database.HabitTask.Remove(selected);
                database.SaveChanges();
                ListTasks.ItemsSource = database.HabitTask.ToList();
            }
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var selectedTask = (HabitTask)ListTasks.SelectedItem;
            if (selectedTask == null)
            {
                MessageBox.Show("выбери чё редачить");
                return;
            }
            var Grid = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var textBlockUp = new TextBlock
            {
                Text = "редачить задачку:",
                FontSize = 14,
                TextAlignment = TextAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(10, 0, 0, 0)
            };
            var textBox = new TextBox
            {
                FontSize = 14,
                Width = 500,
                Height = 150,
                VerticalAlignment = VerticalAlignment.Bottom,
                TextAlignment = TextAlignment.Left,
                Text = selectedTask.Title
            };
            var button = new Button
            {
                Width = 22,
                Height = 22,
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 5, 160),
                Content = "X",
                FontSize = 15
            };
            Grid.Children.Add(textBlockUp);
            Grid.Children.Add(button);
            Grid.Children.Add(textBox);
            editDialog = new Window
            {
                WindowStyle = WindowStyle.None,
                Content = Grid,
                Width = 500,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            textBox.KeyDown += TextBox_KeyDown2;
            button.Click += CloseDialog2;
            editDialog.ShowDialog();
            if (textBox.Text != null && textBox.Text != "")
            {
                selectedTask.Title = textBox.Text;
                database.SaveChanges();
                var allTasks = database.HabitTask.ToList();
                var userTasks = new List<HabitTask>();
                foreach (var task in allTasks)
                {
                    if (task.PersonId == currentPerson.Id)
                    {
                        userTasks.Add(task);
                    }
                }
                ListTasks.ItemsSource = userTasks;
            }
        }
    }
}