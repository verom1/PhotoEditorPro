using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using ImageEditor.Client.Logic;
using ImageEditor.Client.Logic.Tools;
using ImageEditor.Client.Logic.Facade;

namespace ImageEditor.Client
{
    public partial class MainWindow : Window
    {
        private readonly EditorContext _editorContext;
        private readonly FileSystemFacade _facade;

        public MainWindow()
        {
            InitializeComponent();
            _editorContext = new EditorContext();
            _facade = new FileSystemFacade();
            UpdateStatus("Ready!");
        }

        private void OnToolChanged_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string toolTag)
            {
                switch (toolTag) {
                    case "Pointer": _editorContext.SetTool(new PointerTool()); break;
                    case "Crop": _editorContext.SetTool(new CropTool()); break;
                }
                UpdateStatus($"Tool: {toolTag}");
            }
        }

        private void BtnRotate_Click(object sender, RoutedEventArgs e) { _editorContext.RotateSelected(90); RefreshCanvas(); }
        private void BtnFlipH_Click(object sender, RoutedEventArgs e) { _editorContext.FlipSelected(true); RefreshCanvas(); }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox chk && chk.Tag is string tag) {
                bool isActive = chk.IsChecked == true;
                switch (tag) {
                    case "BW": _editorContext.ToggleGrayscale(isActive); break;
                    case "Sepia": _editorContext.ToggleSepia(isActive); break;
                    case "Invert": _editorContext.ToggleInvert(isActive); break;
                }
                RefreshCanvas();
            }
        }

        private void SliderBrightness_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_editorContext != null) { _editorContext.SetBrightness((int)e.NewValue); RefreshCanvas(); }
        }
        private void BtnResetBrightness_Click(object sender, RoutedEventArgs e) => BrightnessSlider.Value = 0;

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp|All|*.*" };
            if (dialog.ShowDialog() == true) {
                try {
                    var bmp = _facade.LoadImage(dialog.FileName);
                    var item = new GraphicItem { Source = bmp, X = 0, Y = 0, Width = bmp.PixelWidth > 800 ? 800 : bmp.PixelWidth, Height = bmp.PixelWidth > 800 ? (800.0/bmp.PixelWidth)*bmp.PixelHeight : bmp.PixelHeight };
                    _editorContext.AddLayer(item); RefreshCanvas();
                } catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "PNG|*.png|JPG|*.jpg", FileName = "Art.png" };
            if (dialog.ShowDialog() == true) _facade.SaveCanvasToFile(MainCanvas, dialog.FileName, System.IO.Path.GetExtension(dialog.FileName).TrimStart('.'));
        }

        private async void BtnUpload_Click(object sender, RoutedEventArgs e)
        {
            string temp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"up_{DateTime.Now.Ticks}.png");
            try {
                _facade.SaveCanvasToFile(MainCanvas, temp, "png");
                string res = await _facade.UploadToServer(temp, "http://localhost:5000/api/projects/upload");
                MessageBox.Show(res);
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        private void BtnUndo_Click(object sender, RoutedEventArgs e) { _editorContext.Undo(); RefreshCanvas(); }
        private void BtnRedo_Click(object sender, RoutedEventArgs e) { _editorContext.Redo(); RefreshCanvas(); }
        private void BtnDuplicate_Click(object sender, RoutedEventArgs e) { _editorContext.DuplicateLastLayer(); RefreshCanvas(); }
        private void BtnGroup_Click(object sender, RoutedEventArgs e) { _editorContext.GroupAllItems(); RefreshCanvas(); }
        private void BtnAdd_Click(object sender, RoutedEventArgs e) { 
            var r = new Random(); 
            _editorContext.AddLayer(new GraphicItem { X = r.Next(50,300), Y = r.Next(50,300), Width = 100, Height = 100, Color = Color.FromRgb((byte)r.Next(255), (byte)r.Next(255), (byte)r.Next(255)) }); 
            RefreshCanvas(); 
        }

        private void MainCanvas_MouseDown(object s, MouseButtonEventArgs e) => _editorContext.HandleMouseDown(MainCanvas, e.GetPosition(MainCanvas));
        private void MainCanvas_MouseMove(object s, MouseEventArgs e) => _editorContext.HandleMouseMove(MainCanvas, e.GetPosition(MainCanvas));
        private void MainCanvas_MouseUp(object s, MouseButtonEventArgs e) => _editorContext.HandleMouseUp(MainCanvas, e.GetPosition(MainCanvas));

        public void RefreshCanvas() => _editorContext.Render(MainCanvas);
        public EditorContext GetContext() => _editorContext;
        private void UpdateStatus(string msg) { if(StatusText!=null) StatusText.Text = msg; }
    }
}