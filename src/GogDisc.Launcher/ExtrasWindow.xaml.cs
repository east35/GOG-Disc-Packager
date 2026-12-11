using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GogDisc.Core;

namespace GogDisc.Launcher;

public partial class ExtrasWindow : Window
{
    private readonly List<(GogAccountFile Extra, CheckBox Box)> _choices = [];
    public IReadOnlyList<GogAccountFile> Selected => _choices.Where(item => item.Box.IsChecked == true).Select(item => item.Extra).ToList();

    public ExtrasWindow(string title, IReadOnlyList<GogAccountFile> extras, IReadOnlyDictionary<string, bool> saved)
    {
        InitializeComponent();
        Title = Heading.Text = $"Extras for {title}";
        foreach (var extra in extras)
        {
            var box = new CheckBox
            {
                Content = new TextBlock { Text = extra.Name, TextWrapping = TextWrapping.Wrap },
                IsChecked = !saved.TryGetValue(extra.Id, out var selected) || selected,
                Margin = new Thickness(0, 10, 0, 10), FontSize = 14,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };
            _choices.Add((extra, box));
            Choices.Children.Add(box);
            box.Checked += (_, _) => RefreshSelection();
            box.Unchecked += (_, _) => RefreshSelection();
        }
        RefreshSelection();
    }

    public Dictionary<string, bool> SelectionState => _choices.ToDictionary(item => item.Extra.Id, item => item.Box.IsChecked == true);
    private void RefreshSelection()
    {
        var count = _choices.Count(item => item.Box.IsChecked == true);
        SelectionCount.Text = $"{count} of {_choices.Count} selected";
        DownloadButton.IsEnabled = count > 0;
    }
    private void SelectAll_Click(object sender, RoutedEventArgs e) { foreach (var item in _choices) item.Box.IsChecked = true; }
    private void DeselectAll_Click(object sender, RoutedEventArgs e) { foreach (var item in _choices) item.Box.IsChecked = false; }
    private void Download_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left) DragMove(); }
}
