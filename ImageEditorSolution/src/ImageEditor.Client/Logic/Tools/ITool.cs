using System.Windows;
using System.Windows.Controls;

namespace ImageEditor.Client.Logic.Tools
{
    public interface ITool
    {
        string Name { get; }
        void OnMouseDown(Canvas canvas, Point point);
        void OnMouseMove(Canvas canvas, Point point);
        void OnMouseUp(Canvas canvas, Point point);
    }
}