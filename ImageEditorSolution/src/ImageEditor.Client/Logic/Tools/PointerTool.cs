using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ImageEditor.Client; 

namespace ImageEditor.Client.Logic.Tools
{
    public class PointerTool : ITool
    {
        public string Name => "Pointer (Move)";
        private bool _isDragging = false;
        private Point _lastMousePosition;
        private GraphicItem? _activeItem;

        public void OnMouseDown(Canvas canvas, Point point)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                var context = mainWindow.GetContext();
                if (context != null && context.Layers.Count > 0)
                {
                    _activeItem = context.Layers[context.Layers.Count - 1];
                    _isDragging = true;
                    _lastMousePosition = point;
                    Mouse.Capture(canvas);
                }
            }
        }

        public void OnMouseMove(Canvas canvas, Point point)
        {
            if (_isDragging && _activeItem != null)
            {
                double deltaX = point.X - _lastMousePosition.X;
                double deltaY = point.Y - _lastMousePosition.Y;

                _activeItem.X += deltaX;
                _activeItem.Y += deltaY;
                _lastMousePosition = point;

                if (Application.Current.MainWindow is MainWindow mainWindow)
                    mainWindow.RefreshCanvas();
            }
        }

        public void OnMouseUp(Canvas canvas, Point point)
        {
            _isDragging = false;
            _activeItem = null;
            Mouse.Capture(null);
        }
    }
}