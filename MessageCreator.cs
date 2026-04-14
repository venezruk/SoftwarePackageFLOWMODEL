using GalaSoft.MvvmLight.Command;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoftwarePackageFLOWMODEL
{
    /// <summary>
    /// Класс, хранящий в себе метод создания сообщения с информацией
    /// </summary>
    class MessageCreator
    {
        public Window Window { get; set; }

        // Метод создания сообщения
        public Window CreateMessageWindow(string MessageText, string Title, string Answer)
        {
            Window = new Window
            {
                Title = Title,
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Icon = Application.Current.MainWindow.Icon,
                Background = (Brush)new BrushConverter().ConvertFrom("#D9D9D9"),
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Children =
                    {
                new TextBlock
                {
                    TextWrapping = TextWrapping.Wrap,
                    Text = MessageText,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 16,
                    Margin = new Thickness(0, 0, 0, 20),
                    Foreground = (Brush)new BrushConverter().ConvertFrom("#373737")
                },
                new Button
                {
                    Background = (Brush)new BrushConverter().ConvertFrom("#373737"),
                    Content = Answer,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    BorderBrush = new SolidColorBrush(Color.FromRgb(55,55,55)),
                    Foreground = (Brush)new BrushConverter().ConvertFrom("#D9D9D9"),
                    Command = new RelayCommand(() => Window.Close()),
                }
            }
                }
            };

            return Window;
        }

    }

    /// <summary>
    /// Класс, хранящий в себе метод создания сообщения с выбором ответа
    /// </summary>
    class QuestionDialog : Window
    {
        public event Action<bool> OnResult;

        public QuestionDialog(string QuestionText, string Title)
        {
            this.Title = Title;
            this.SizeToContent = SizeToContent.WidthAndHeight;
            this.ResizeMode = ResizeMode.NoResize;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.Icon = Application.Current.MainWindow?.Icon;
            this.Background = (Brush)new BrushConverter().ConvertFrom("#D9D9D9");

            this.Content = new StackPanel
            {
                Margin = new Thickness(20),
                Children =
            {
                new TextBlock
                {
                    Text = QuestionText,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 16,
                    Margin = new Thickness(0, 0, 0, 20),
                    Foreground = (Brush)new BrushConverter().ConvertFrom("#373737")
                },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Children =
                    {
                        new Button
                        {
                            Background = (Brush)new BrushConverter().ConvertFrom("#373737"),
                            Content = "Да!",
                            Width = 100,
                            Margin = new Thickness(0, 0, 10, 0),
                            BorderBrush = new SolidColorBrush(Color.FromRgb(55,55,55)),
                            Foreground = (Brush)new BrushConverter().ConvertFrom("#D9D9D9"),
                            Command = new RelayCommand(() =>
                            {
                                OnResult?.Invoke(true);
                                this.Close();
                            })
                        },
                        new Button
                        {
                            Background = (Brush)new BrushConverter().ConvertFrom("#373737"),
                            Content = "Нет!",
                            Width = 100,
                            BorderBrush = new SolidColorBrush(Color.FromRgb(55,55,55)),
                            Foreground = (Brush)new BrushConverter().ConvertFrom("#D9D9D9"),
                            Command = new RelayCommand(() =>
                            {
                                OnResult?.Invoke(false);
                                this.Close();
                            })
                        }
                    }
                }
            }
            };
        }
    }
}