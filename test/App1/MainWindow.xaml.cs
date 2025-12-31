using System;
using App1.ViewModels;
using Microsoft.UI.Xaml;

namespace App1
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var modelPath =$"{AppContext.BaseDirectory}vosk-model-small-en-us-0.15";

            Root.DataContext = new MainWindowVM(
                new AudioToTextVoskModel(modelPath),
                this.DispatcherQueue);
        }
    }
}
