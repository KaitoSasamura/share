using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.InteropServices;

namespace testWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private const int BufferSize = 4096;

    [DllImport("readUSB.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void Read_Usb(StringBuilder buffer, int BufferSize);

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;  // ウィンドウ読み込み時に実行
    }
    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadUsbDevicesAsync();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadUsbDevicesAsync();
    }
    private async Task LoadUsbDevicesAsync()
    {
        // UIを「読み込み中」に
        UsbOutputTextBox.Text = "USBデバイスを読み込み中...\n";

       string result = await Task.Run(() =>
        {
            var sb = new StringBuilder(BufferSize);
            try
            {
                Read_Usb(sb, sb.Capacity);
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return $"エラー: {ex.Message}";
            }
        });
        // UIに結果を表示
        UsbOutputTextBox.Text = result;
    }
    // public static string GetUsbDevices()
    // {
    //     var sb = new StringBuilder(BufferSize);
    //     Read_USB(sb, sb.Capacity);
    //     return sb.ToString();
    // }
}