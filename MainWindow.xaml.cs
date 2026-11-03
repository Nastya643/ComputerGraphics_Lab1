using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Lab1.Configure;
using Lab1.Transformations;

namespace Lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private readonly List<TextBox> _partModelTextBoxes;

        public MainWindow()
        {
            InitializeComponent();
            ConfigureChart.Configure(ProjectChart, ProjectChartArea);
            ConfigureModel.Paint(ProjectChart);
            Modifying.ConfigureModifying(ProjectChart);
            DistancePart();
            _partModelTextBoxes = new List<TextBox>
            {
                PartModel1TextBox, PartModel2TextBox, PartModel3TextBox, PartModel4TextBox,
                PartModel5TextBox, PartModel6TextBox, PartModel7TextBox, PartModel8TextBox,
                PartModel9TextBox, PartModel10TextBox, PartModel11TextBox, PartModel12TextBox
            };
            EnableAllTextBoxes();
        }

        private void ModifyingButton_OnClick(object sender, RoutedEventArgs e)
        {
            var enabledTextBox = _partModelTextBoxes.FirstOrDefault(textBox => textBox.IsEnabled);

            Modifying.DoModifying(enabledTextBox?.Name.Replace("TextBox", ""), Convert.ToDouble(enabledTextBox?.Text));
            DistancePart();
            EnableAllTextBoxes();
        }

        private void PartModelTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_partModelTextBoxes is null) return;
            foreach (var textBox in _partModelTextBoxes.Where(textBox => textBox != sender))
            {
                textBox.IsEnabled = false;
            }
        }

        private void EnableAllTextBoxes()
        {
            foreach (var textBox in _partModelTextBoxes)
            {
                textBox.IsEnabled = true;
            }
        }

        private void OnTransformationTypeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(TransformationTypeListBox.SelectedItem is ListBoxItem selectedItem)) return;
            var transformationType = selectedItem.Content.ToString();

            ChangeSizePanel.Visibility = Visibility.Collapsed;
            EuclideanPanel.Visibility = Visibility.Collapsed;
            IndividualAffinePanel.Visibility = Visibility.Collapsed;
            AffinePanel.Visibility = Visibility.Collapsed;
            ProjectivePanel.Visibility = Visibility.Collapsed;

            switch (transformationType)
            {
                case "Зміна розміру і масштабу":
                    ChangeSizePanel.Visibility = Visibility.Visible;
                    break;
                case "Евклідові":
                    EuclideanPanel.Visibility = Visibility.Visible;
                    break;
                case "Окремі афінні":
                    IndividualAffinePanel.Visibility = Visibility.Visible;
                    break;
                case "Афінні":
                    AffinePanel.Visibility = Visibility.Visible;
                    break;
                case "Проективні":
                    ProjectivePanel.Visibility = Visibility.Visible;
                    break;
            }
        }


        private void DistancePart()
        {
            var figurePartSeries = ProjectChart.Series.Where(series => series.Name.Contains("PartModel"));

            foreach (var series in figurePartSeries)
            {
                var x1 = series.Points[0].XValue;
                var y1 = series.Points[0].YValues[0];
                var x2 = series.Points[series.Points.Count - 1].XValue;
                var y2 = series.Points[series.Points.Count - 1].YValues[0];
                var distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

                if (series.Points.Count != 2)
                {
                    distance /= 2;

                    if (distance == 0)
                    {
                        x1 = series.Points[0].XValue;
                        y1 = series.Points[0].YValues[0];
                        x2 = series.Points[series.Points.Count / 2].XValue;
                        y2 = series.Points[series.Points.Count / 2].YValues[0];
                        distance = (Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2))) / 2;
                    }
                }

                var textBoxName = series.Name + "TextBox";

                if (FindName(textBoxName) is TextBox textBox)
                {
                    textBox.Text = distance.ToString("F0");
                }
            }
        }


        private void ChangeDisplayButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(MinimumTextBox.Text, out double min))
                {
                    MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(MaximumTextBox.Text, out double max))
                {
                    MessageBox.Show("Неправильний формат для Максимум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (min >= max)
                {
                    MessageBox.Show("Мінімум  повинен бути меншим за Максимум.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ProjectChartArea.AxisX.Minimum = min;
                ProjectChartArea.AxisX.Maximum = max;
                ProjectChartArea.AxisX.Interval = (max - min) / 10;

                ProjectChartArea.AxisY.Minimum = min;
                ProjectChartArea.AxisY.Maximum = max;
                ProjectChartArea.AxisY.Interval = (max - min) / 10;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void TranslationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(TranslationXTextBox.Text, out double translationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(TranslationYTextBox.Text, out double translationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Translation.DoTranslation(ProjectChart, translationX, translationY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RotationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(RotationXTextBox.Text, out double rotationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationYTextBox.Text, out double rotationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationAngleTextBox.Text, out double rotationAngle))
                {
                    MessageBox.Show("Неправильний формат для параметра Кут. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Rotation.DoRotation(ProjectChart, rotationX, rotationY, rotationAngle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void SymmetryButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(SymmetryXTextBox.Text, out double symmetryX))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр X симетрії. Введіть число.",
                        "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(SymmetryYTextBox.Text, out double symmetryY))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр Y симетрії. Введіть число.",
                        "Помилка вводу", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Symmetry.DoSymmetry(ProjectChart, symmetryX, symmetryY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void ScalingButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(ScaleXTextBox.Text, out double scaleX))
                {
                    MessageBox.Show("Неправильний формат для параметра Масштаб X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ScaleYTextBox.Text, out double scaleY))
                {
                    MessageBox.Show("Неправильний формат для параметра Масштаб Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Scaling.DoScaling(ProjectChart, scaleX, scaleY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ClearButton_OnClick(object sender, RoutedEventArgs e)
        {
            ProjectChart.Series.Clear();
            ConfigureChart.Configure(ProjectChart, ProjectChartArea);
            ConfigureModel.Paint(ProjectChart);
            DistancePart();
            EnableAllTextBoxes();
        }

        private void AffineButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(AffineXxTextBox.Text, out double affineXx))
                {
                    MessageBox.Show("Неправильний формат для параметра Xx. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(AffineXyTextBox.Text, out double affineXy))
                {
                    MessageBox.Show("Неправильний формат для параметра Xy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(AffineYxTextBox.Text, out double affineYx))
                {
                    MessageBox.Show("Неправильний формат для параметра Yx. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(AffineYyTextBox.Text, out double affineYy))
                {
                    MessageBox.Show("Неправильний формат для параметра Yy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(AffineOxTextBox.Text, out double affineOx))
                {
                    MessageBox.Show("Неправильний формат для параметра Ox. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(AffineOyTextBox.Text, out double affineOy))
                {
                    MessageBox.Show("Неправильний формат для параметра Oy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Affine.DoAffine(ProjectChart, affineXx, affineXy, affineYx, affineYy, affineOx, affineOy);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ProjectiveButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(ProjectiveXxTextBox.Text, out double projectiveXx))
                {
                    MessageBox.Show("Неправильний формат для параметра Xx. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectiveXyTextBox.Text, out double projectiveXy))
                {
                    MessageBox.Show("Неправильний формат для параметра Xy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectiveYxTextBox.Text, out double projectiveYx))
                {
                    MessageBox.Show("Неправильний формат для параметра Yx. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectiveYyTextBox.Text, out double projectiveYy))
                {
                    MessageBox.Show("Неправильний формат для параметра Yy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectiveOxTextBox.Text, out double projectiveOx))
                {
                    MessageBox.Show("Неправильний формат для параметра Ox. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectiveOyTextBox.Text, out double projectiveOy))
                {
                    MessageBox.Show("Неправильний формат для параметра Oy. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectivewXTextBox.Text, out double projectivewX))
                {
                    MessageBox.Show("Неправильний формат для параметра wX. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectivewYTextBox.Text, out double projectivewY))
                {
                    MessageBox.Show("Неправильний формат для параметра wY. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(ProjectivewOTextBox.Text, out double projectivewO))
                {
                    MessageBox.Show("Неправильний формат для параметра wO. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Projective.DoProjective(ProjectChart, projectiveXx, projectiveXy, projectiveYx, projectiveYy,
                    projectiveOx, projectiveOy, projectivewX, projectivewY, projectivewO);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}