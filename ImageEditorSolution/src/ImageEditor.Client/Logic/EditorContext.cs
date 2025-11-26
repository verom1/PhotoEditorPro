using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ImageEditor.Client.Logic.History;
using ImageEditor.Client.Logic.Tools;

namespace ImageEditor.Client.Logic
{
    public class EditorContext
    {
        private ITool _currentTool = new PointerTool();
        public List<GraphicItem> Layers { get; private set; } = new List<GraphicItem>();
        private readonly HistoryManager _historyManager = new HistoryManager();

        public void SetTool(ITool tool) => _currentTool = tool;
        public ITool GetCurrentTool() => _currentTool;

        public void AddLayer(GraphicItem item)
        {
            SaveState();
            if (item.OriginalSource == null && item.Source != null)
                item.OriginalSource = item.Source.Clone();
            Layers.Add(item);
        }

        public void DuplicateLastLayer()
        {
            if (Layers.Count == 0) return;
            SaveState();
            var lastItem = Layers[Layers.Count - 1];
            Layers.Add(lastItem.Clone());
        }

        public void GroupAllItems()
        {
            if (Layers.Count < 2) return;
            SaveState();
            var group = new GroupItem { Width = 800, Height = 600 };
            group.Children.AddRange(Layers);
            Layers.Clear();
            Layers.Add(group);
        }

        public void ApplyCrop(GraphicItem item, Int32Rect rect)
        {
            if (item.OriginalSource == null) return;
            SaveState();
            try
            {
                var croppedOriginal = new CroppedBitmap(item.OriginalSource, rect);
                var newOriginal = new WriteableBitmap(croppedOriginal);
                newOriginal.Freeze();
                item.OriginalSource = newOriginal;
                RecalculateImage(item);
            }
            catch (Exception ex) { MessageBox.Show($"Crop Error: {ex.Message}"); }
        }

        public void ToggleGrayscale(bool isActive) => UpdateFilter(i => i.IsGrayscale = isActive);
        public void ToggleSepia(bool isActive) => UpdateFilter(i => i.IsSepia = isActive);
        public void ToggleInvert(bool isActive) => UpdateFilter(i => i.IsInverted = isActive);
        public void SetBrightness(int value) => UpdateFilter(i => i.Brightness = value);
        public void RotateSelected(double angle) => UpdateFilter(i => i.RotationAngle += angle, reRender: false);

        public void FlipSelected(bool horizontal)
        {
             if (Layers.Count == 0) return;
             SaveState();
             var item = Layers[Layers.Count - 1];
             if (item.OriginalSource != null)
             {
                 var scaleX = horizontal ? -1 : 1;
                 var scaleY = horizontal ? 1 : -1;
                 var transform = new ScaleTransform(scaleX, scaleY);
                 var flipped = new TransformedBitmap(item.OriginalSource, transform);
                 var newOriginal = new WriteableBitmap(flipped);
                 newOriginal.Freeze();
                 item.OriginalSource = newOriginal;
                 RecalculateImage(item);
             }
        }

        private void UpdateFilter(Action<GraphicItem> updateAction, bool reRender = true)
        {
            if (Layers.Count == 0) return;
            var item = Layers[Layers.Count - 1];
            updateAction(item);
            if (reRender) RecalculateImage(item);
        }

        private void RecalculateImage(GraphicItem item)
        {
            if (item.OriginalSource == null) return;
            BitmapSource currentBitmap = item.OriginalSource;

            if (currentBitmap.Format != PixelFormats.Pbgra32)
                currentBitmap = new FormatConvertedBitmap(currentBitmap, PixelFormats.Pbgra32, null, 0);

            int width = currentBitmap.PixelWidth;
            int height = currentBitmap.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            currentBitmap.CopyPixels(pixels, stride, 0);

            bool doGray = item.IsGrayscale;
            bool doSepia = item.IsSepia;
            bool doInvert = item.IsInverted;
            int brightness = item.Brightness;

            if (!doGray && !doSepia && !doInvert && brightness == 0)
            {
                item.Source = item.OriginalSource;
                return;
            }

            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte b = pixels[i]; byte g = pixels[i + 1]; byte r = pixels[i + 2];

                if (doGray) { byte gray = (byte)((r * 0.3) + (g * 0.59) + (b * 0.11)); r = g = b = gray; }
                if (doSepia) {
                    double tr = 0.393 * r + 0.769 * g + 0.189 * b;
                    double tg = 0.349 * r + 0.686 * g + 0.168 * b;
                    double tb = 0.272 * r + 0.534 * g + 0.131 * b;
                    r = (byte)Math.Min(255, tr); g = (byte)Math.Min(255, tg); b = (byte)Math.Min(255, tb);
                }
                if (doInvert) { r = (byte)(255 - r); g = (byte)(255 - g); b = (byte)(255 - b); }
                if (brightness != 0) {
                    r = (byte)Math.Clamp(r + brightness, 0, 255);
                    g = (byte)Math.Clamp(g + brightness, 0, 255);
                    b = (byte)Math.Clamp(b + brightness, 0, 255);
                }
                pixels[i] = b; pixels[i + 1] = g; pixels[i + 2] = r;
            }
            item.Source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, pixels, stride);
        }

        private void SaveState() => _historyManager.PushState(new EditorMemento(Layers));

        public void Undo() {
            if (!_historyManager.CanUndo) return;
            var old = _historyManager.Undo(new EditorMemento(Layers));
            if (old != null) { Layers = old.Items; foreach(var l in Layers) RecalculateImage(l); }
        }

        public void Redo() {
            if (!_historyManager.CanRedo) return;
            var next = _historyManager.Redo(new EditorMemento(Layers));
            if (next != null) { Layers = next.Items; foreach(var l in Layers) RecalculateImage(l); }
        }

        public void Render(Canvas canvas)
        {
            canvas.Children.Clear();
            foreach (var item in Layers) RenderItem(canvas, item, 0, 0);
        }

        private void RenderItem(Canvas canvas, GraphicItem item, double pX, double pY)
        {
            if (item.IsGroup && item is GroupItem group)
            {
                foreach (var child in group.Children) RenderItem(canvas, child, pX + group.X, pY + group.Y);
                return;
            }
            if (item.Source == null) return;

            var img = new Image { Source = item.Source, Width = item.Width, Height = item.Height, Stretch = Stretch.Fill };
            if (item.RotationAngle != 0)
            {
                var tr = new TransformGroup();
                tr.Children.Add(new RotateTransform(item.RotationAngle, item.Width / 2, item.Height / 2));
                img.RenderTransform = tr;
            }
            Canvas.SetLeft(img, pX + item.X);
            Canvas.SetTop(img, pY + item.Y);
            canvas.Children.Add(img);
        }

        public void HandleMouseDown(Canvas c, Point p) => _currentTool.OnMouseDown(c, p);
        public void HandleMouseMove(Canvas c, Point p) => _currentTool.OnMouseMove(c, p);
        public void HandleMouseUp(Canvas c, Point p) => _currentTool.OnMouseUp(c, p);
    }
}