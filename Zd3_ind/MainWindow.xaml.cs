using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Zad3_Playlist
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Car> allCars = new List<Car>();

        public MainWindow()
        {
            InitializeComponent();

            // Показываем поле Л.с. только для спортивной
            cmbCarType.SelectionChanged += (s, e) =>
            {
                bool isSport = (cmbCarType.SelectedItem as ComboBoxItem)?.Content.ToString() == "Спортивная";
                lblHp.Visibility = isSport ? Visibility.Visible : Visibility.Collapsed;
                txtHp.Visibility = isSport ? Visibility.Visible : Visibility.Collapsed;
            };

            UpdateUI();
        }

        // Добавление машины
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double mileage = double.Parse(txtProbeg.Text);
                double consumption = double.Parse(txtRashod.Text);
                int year = int.Parse(txtYear.Text);
                string type = (cmbCarType.SelectedItem as ComboBoxItem)?.Content.ToString();

                Car newCar;
                if (type == "Спортивная")
                {
                    double hp = double.Parse(txtHp.Text);
                    newCar = new SportCar
                    {
                        Probeg = mileage,
                        Rashod = consumption,
                        Year = year,
                        Horsepower = hp
                    };
                }
                else
                {
                    newCar = new Car
                    {
                        Probeg = mileage,
                        Rashod = consumption,
                        Year = year
                    };
                }

                allCars.Add(newCar);
                UpdateUI();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Тестовые данные
        private void btnTest_Click(object sender, RoutedEventArgs e)
        {
            // Обычные машины
            for (int i = 1; i <= 3; i++)
            {
                allCars.Add(new Car
                {
                    Probeg = 50000 + i * 10000,
                    Rashod = 0.08 + i * 0.01,
                    Year = 2010 + i
                });
            }

            // Спортивные машины
            for (int i = 1; i <= 2; i++)
            {
                allCars.Add(new SportCar
                {
                    Probeg = 20000 + i * 5000,
                    Rashod = 0.12 + i * 0.02,
                    Year = 2018 + i,
                    Horsepower = 300 + i * 50
                });
            }

            UpdateUI();
        }

        // Сортировка по Qp
        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            var result = allCars.OrderBy(c => c.Qp).ToList();
            ShowResult(result, "Сортировка по Qp");
        }

        // Топ 3 по Q
        private void BtnTop_Click(object sender, RoutedEventArgs e)
        {
            var result = allCars.OrderByDescending(c => c.Q).Take(3).ToList();
            ShowResult(result, "Топ по Q");
        }

        // Среднее Qp
        private void BtnSred_Click(object sender, RoutedEventArgs e)
        {
            if (allCars.Count == 0)
            {
                txtResult.Text = "Нет данных";
                return;
            }
            double avg = allCars.Average(c => c.Qp);
            txtResult.Text = $"Среднее Qp = {avg:F2}";
            UpdateUI(); // показываем все машины
        }

        // Самая старая машина
        private void BtnStar_Click(object sender, RoutedEventArgs e)
        {
            if (allCars.Count == 0)
            {
                txtResult.Text = "Нет данных";
                return;
            }
            var oldest = allCars.OrderBy(c => c.Year).First();
            txtResult.Text = $"Самая старая: {oldest}";
            UpdateUI();
        }

        // Только спортивные
        private void BtnSport_Click(object sender, RoutedEventArgs e)
        {
            ShowResult(allCars.OfType<SportCar>().Cast<Car>().ToList(), "Спортивные машины");
        }

        // Удаление по индексу
        private void BtnDelIndx_Click(object sender, RoutedEventArgs e)
        {
            int Index = lstCars.SelectedIndex;

            if (allCars.Count > 0)
            RemoveCar(Index); // удаляем первый
            else
                txtResult.Text = "Нет машин для удаления";
        }

        // Удаление последнего объекта
        private void BtnDelLast_Click(object sender, RoutedEventArgs e)
        {
            if (allCars.Count > 0)
                RemoveCar(allCars[allCars.Count - 1]);
            else
                txtResult.Text = "Нет машин для удаления";
        }

        // Сброс - показываем все машины
        private void BtnSbros_Click(object sender, RoutedEventArgs e)
        {
            UpdateUI();
            txtResult.Text = "Показаны все машины";
        }

        // Обновление интерфейса
        private void UpdateUI()
        {
            // Просто выводим все машины в ListBox
            lstCars.Items.Clear();
            foreach (var car in allCars)
            {
                lstCars.Items.Add(car.ToString());
            }

            // Обновляем статистику
            int sportCount = allCars.OfType<SportCar>().Count();
            double avgQp = allCars.Count > 0 ? allCars.Average(c => c.Qp) : 0;
            txtStats.Text = $"Всего: {allCars.Count} | Спортивных: {sportCount} | Средний Qp: {avgQp:F2}";
        }

        // Показать результат фильтрации
        private void ShowResult(List<Car> cars, string message)
        {
            lstCars.Items.Clear();
            foreach (var car in cars)
            {
                lstCars.Items.Add(car.ToString());
            }
            txtResult.Text = message;
        }

        // Перегрузка 1: удаление по индексу
        private void RemoveCar(int index)
        {
            if (index >= 0 && index < allCars.Count)
            {
                allCars.RemoveAt(index);
                UpdateUI();
                txtResult.Text = $"Удалён элемент с индексом {index}";
            }
        }

        // Перегрузка 2: удаление по объекту
        private void RemoveCar(Car car)
        {
            if (allCars.Remove(car))
            {
                UpdateUI();
                txtResult.Text = $"Удалён: {car}";
            }
        }

        // Очистка полей
        private void ClearInputs()
        {
            txtProbeg.Text = "";
            txtRashod.Text = "";
            txtYear.Text = "";
            txtHp.Text = "";
        }
    }
}
