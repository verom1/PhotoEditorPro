using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ImageEditor.Client.Logic;

namespace ImageEditor.Client.Logic.Tools
{
    public class CropTool : ITool
    {
        public string Name => "Crop Tool";
        private bool _isSelecting = false;
        private Point _startPoint;
        private Rectangle? _selectionRect;

        public void OnMouseDown(Canvas canvas, Point point)
        {
            _isSelecting = true;
            _startPoint = point;
            if (_selectionRect != null) canvas.Children.Remove(_selectionRect);

            _selectionRect = new Rectangle
            {
                Stroke = Brushes.Red,
                StrokeThickness = 2,
                StrokeDashArray = new DoubleCollection { 4, 2 },
                Fill = new SolidColorBrush(Color.FromArgb(50, 255, 0, 0))
            };
            Canvas.SetLeft(_selectionRect, point.X);
            Canvas.SetTop(_selectionRect, point.Y);
            canvas.Children.Add(_selectionRect);
            Mouse.Capture(canvas);
        }

        public void OnMouseMove(Canvas canvas, Point point)
        {
            if (!_isSelecting || _selectionRect == null) return;
            double x = Math.Min(point.X, _startPoint.X);
            double y = Math.Min(point.Y, _startPoint.Y);
            double w = Math.Abs(point.X - _startPoint.X);
            double h = Math.Abs(point.Y - _startPoint.Y);
            _selectionRect.Width = w;
            _selectionRect.Height = h;
            Canvas.SetLeft(_selectionRect, x);
            Canvas.SetTop(_selectionRect, y);
        }

        public void OnMouseUp(Canvas canvas, Point point)
        {
            _isSelecting = false;
            Mouse.Capture(null);
            if (_selectionRect == null) return;

            double selX = Canvas.GetLeft(_selectionRect);
            double selY = Canvas.GetTop(_selectionRect);
            double selW = _selectionRect.Width;
            double selH = _selectionRect.Height;

            canvas.Children.Remove(_selectionRect);
            _selectionRect = null;

            if (selW < 10 || selH < 10) return;
            if (MessageBox.Show("Crop image?", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                var context = mainWindow.GetContext();
                if (context != null && context.Layers.Count > 0)
                {
                    var activeLayer = context.Layers[context.Layers.Count - 1];
                    if (activeLayer.OriginalSource is BitmapSource bmp)
                    {
                        double relX = selX - activeLayer.X;
                        double relY = selY - activeLayer.Y;
                        double scaleX = bmp.PixelWidth / activeLayer.Width;
                        double scaleY = bmp.PixelHeight / activeLayer.Height;

                        int pX = (int)(relX * scaleX);
                        int pY = (int)(relY * scaleY);
                        int pW = (int)(selW * scaleX);
                        int pH = (int)(selH * scaleY);

                        if (pX < 0) { pW += pX; pX = 0; }
                        if (pY < 0) { pH += pY; pY = 0; }
                        if (pX + pW > bmp.PixelWidth) pW = bmp.PixelWidth - pX;
                        if (pY + pH > bmp.PixelHeight) pH = bmp.PixelHeight - pY;

                        if (pW > 0 && pH > 0)
                        {
                            context.ApplyCrop(activeLayer, new Int32Rect(pX, pY, pW, pH));
                            activeLayer.Width = selW;
                            activeLayer.Height = selH;
                            activeLayer.X = selX;
                            activeLayer.Y = selY;
                            mainWindow.RefreshCanvas();
                        }
                    }
                }
            }
        }
    }
}