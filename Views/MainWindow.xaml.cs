using LexicalAnalyzer.Services;
using LexicalAnalyzer.ViewModels;
using System.Windows;


namespace LexicalAnalyzer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            DataContext = new MainWindowViewModel(
                new AnalyzingService());

            InitializeComponent();
        }
    }
}