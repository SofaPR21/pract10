using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using pract10.Patterns;

namespace pract10;

public partial class MainWindow : Window
{
    private readonly List<ITextTransform> _allOperations = new();
    private readonly ObservableCollection<ITextTransform> _availableOperations = new();
    private readonly ObservableCollection<ITextTransform> _selectedOperations = new();

    private bool _hasSourceText;

    public MainWindow()
    {
        InitializeComponent();

        AvailableOperationsListBox.ItemsSource = _availableOperations;
        SelectedOperationsListBox.ItemsSource = _selectedOperations;

        var creators = new List<TextTransformCreator>
        {
            new UpperCaseTransformCreator(),
            new LowerCaseTransformCreator(),
            new RemoveExtraSpacesTransformCreator()
        };

        foreach (TextTransformCreator creator in creators)
        {
            _allOperations.Add(creator.CreateTransform());
        }

        RefreshAvailableOperations();
        UpdatePreview();
    }

    private void OpenFileButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Открыть текстовый файл",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            string text = File.ReadAllText(dialog.FileName);

            SourceTextBox.Text = text;
            _hasSourceText = true;
            FilePathTextBlock.Text = "Файл: " + dialog.FileName;

            UpdatePreview();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            MessageBox.Show(
                this,
                "Не удалось открыть файл:\n" + ex.Message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void SaveResultButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_hasSourceText)
        {
            MessageBox.Show(
                this,
                "Сначала откройте текстовый файл.",
                "Сохранение",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        UpdatePreview();

        var dialog = new SaveFileDialog
        {
            Title = "Сохранить результат",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            DefaultExt = ".txt",
            AddExtension = true,
            FileName = "result.txt"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, PreviewTextBox.Text, new UTF8Encoding(true));

            StatusTextBlock.Text = "Результат сохранён: " + dialog.FileName;
            MessageBox.Show(
                this,
                "Файл сохранён:\n" + dialog.FileName,
                "Сохранение",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            MessageBox.Show(
                this,
                "Не удалось сохранить файл:\n" + ex.Message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void AddOperationButton_Click(object sender, RoutedEventArgs e)
    {
        if (AvailableOperationsListBox.SelectedItem is not ITextTransform operation)
        {
            StatusTextBlock.Text = "Выберите операцию в списке доступных.";
            return;
        }

        _selectedOperations.Add(operation);
        RefreshAvailableOperations();
        SelectedOperationsListBox.SelectedItem = operation;

        UpdatePreview();
    }

    private void RemoveOperationButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOperationsListBox.SelectedItem is not ITextTransform operation)
        {
            StatusTextBlock.Text = "Выберите операцию в списке порядка выполнения.";
            return;
        }

        _selectedOperations.Remove(operation);
        RefreshAvailableOperations();

        UpdatePreview();
    }

    private void MoveUpButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOperationsListBox.SelectedItem is not ITextTransform operation)
        {
            StatusTextBlock.Text = "Выберите операцию для перемещения.";
            return;
        }

        int index = _selectedOperations.IndexOf(operation);
        if (index <= 0)
        {
            StatusTextBlock.Text = "Операция уже находится в начале списка.";
            return;
        }

        _selectedOperations.Move(index, index - 1);
        SelectedOperationsListBox.SelectedItem = operation;

        UpdatePreview();
    }

    private void MoveDownButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOperationsListBox.SelectedItem is not ITextTransform operation)
        {
            StatusTextBlock.Text = "Выберите операцию для перемещения.";
            return;
        }

        int index = _selectedOperations.IndexOf(operation);
        if (index < 0 || index >= _selectedOperations.Count - 1)
        {
            StatusTextBlock.Text = "Операция уже находится в конце списка.";
            return;
        }

        _selectedOperations.Move(index, index + 1);
        SelectedOperationsListBox.SelectedItem = operation;

        UpdatePreview();
    }

    private void RefreshAvailableOperations()
    {
        _availableOperations.Clear();

        foreach (ITextTransform operation in _allOperations)
        {
            if (!_selectedOperations.Contains(operation))
            {
                _availableOperations.Add(operation);
            }
        }
    }

    private void UpdatePreview()
    {
        if (!_hasSourceText)
        {
            PreviewTextBox.Text = string.Empty;
            StatusTextBlock.Text = "Откройте текстовый файл.";
            return;
        }

        var builder = new TextProcessingPipelineBuilder();

        foreach (ITextTransform operation in _selectedOperations)
        {
            builder.AddOperation(operation);
        }

        TextProcessingPipeline pipeline = builder.Build();
        PreviewTextBox.Text = pipeline.Process(SourceTextBox.Text);

        if (_selectedOperations.Count == 0)
        {
            StatusTextBlock.Text = "Операции не выбраны — показан исходный текст.";
        }
        else
        {
            string order = string.Join(" → ", _selectedOperations.Select(operation => operation.Name));
            StatusTextBlock.Text = "Порядок обработки: " + order;
        }
    }
}
