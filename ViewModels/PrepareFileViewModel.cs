using LexicalAnalyzer.Analyzing.Optimization;
using LexicalAnalyzer.Analyzing.SyntaxAnalyzing;
using LexicalAnalyzer.Services;
using LexicalAnalyzer.WpfHelpers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace LexicalAnalyzer.ViewModels
{
    public class PrepareFileViewModel : ViewModel
    {
        private AnalyzingService _analyzingService;

        public PrepareFileViewModel(AnalyzingService analyzingService, 
            Action<IEnumerable<TokenInfo>> updateTokensTableDelegate,
            Action<GramSymbol> updateSyntaxTreeDelegate,
            Action clearSyntaxTreeDelegate,
            Action<IEnumerable<Triad>> setTriadsDelegate)
        {
            _analyzingService = analyzingService;

            SelectFileCommand = new RelayCommand(
                o =>
                {
                    var openFileDialog = new OpenFileDialog();

                    openFileDialog.Filter = "Text files (*.txt)|*.txt";

                    if (openFileDialog.ShowDialog() == true)
                    {
                        SelectedFile = openFileDialog.FileName;
                    }
                },

                o => true);

            LoadFileCommand = new RelayCommand(
                o =>
                {
                    if (File.Exists(SelectedFile))
                    {
                        var text = File.ReadAllText(SelectedFile);

                        LoadedText = new FlowDocument(new Paragraph(new Run(text)));

                        var analyzingResult = _analyzingService.Analyze(text);

                        updateTokensTableDelegate.Invoke(analyzingResult.LexicalResult.Tokens);

                        if (analyzingResult.LexicalResult.IsSuccessful)
                        {
                            MessageBox.Show("лексический анализ проведен успешно! Лексических ошибок не найдено.");

                            if (analyzingResult.SyntaxResult.IsSuccessful)
                            {
                                updateSyntaxTreeDelegate.Invoke(analyzingResult.SyntaxResult.AssociatedSymbol);
                                setTriadsDelegate.Invoke(analyzingResult.SyntaxResult.AssociatedSymbol.ToTriads());
                                MessageBox.Show("Синтаксический анализ проведен успешно! Синтаксических ошибок не найдено.");
                            }
                            else
                            {
                                clearSyntaxTreeDelegate.Invoke();
                                var errorPosition = analyzingResult.SyntaxResult.AssociatedSymbol.StartPosition;
                                var sym = analyzingResult.SyntaxResult.AssociatedSymbol.Value;
                                MessageBox.Show($"Проанализораванный текст содержит синтаксическую ошибку! Неожиданный символ «{sym}». Позиция в исходном тесте {errorPosition}");
                            }
                        }
                        else
                        {
                            clearSyntaxTreeDelegate.Invoke();
                            MessageBox.Show($"Проанализированный текст содержит лексическую ошибку! Позиция в исходном тексте: {analyzingResult.LexicalResult.ErrorPosition}");
                        }
                    }
                    else
                    {
                        MessageBox.Show("По указанному пути файл не существует!");
                    }
                },
                o => (string)o != "");
        }

        public RelayCommand SelectFileCommand { get; private set; }

        public RelayCommand LoadFileCommand { get; private set; }

        private string _selectedFile;
        public string SelectedFile
        {
            get => _selectedFile;
            set
            {
                _selectedFile = value;
                OnPropertyChanged();
            }
        }

        private FlowDocument _loadedText;
        public FlowDocument LoadedText
        {
            get => _loadedText;
            set
            {
                _loadedText = value;
                OnPropertyChanged();
            }
        }
    }
}
