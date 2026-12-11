using System.Windows;
using System.Windows.Input;
using GogDisc.Core;
namespace GogDisc.Launcher;
public partial class PlayTaskWindow : Window
{
    public GogPlayTask? Selected => TaskList.SelectedItem as GogPlayTask;
    public PlayTaskWindow(string title, IReadOnlyList<GogPlayTask> tasks)
    {
        InitializeComponent();
        GameTitle.Text = title;
        TaskList.ItemsSource = tasks;
        TaskList.SelectedIndex = 0;
    }
    private void Play_Click(object sender, RoutedEventArgs e) { if (Selected is not null) DialogResult = true; }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left) DragMove(); }
}
