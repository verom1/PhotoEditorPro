using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ImageEditor.Client.Logic
{
    public interface IPrototype<T>
    {
        T Clone();
    }

    // Базовий клас шару
    public class GraphicItem : IPrototype<GraphicItem>
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        
        public BitmapSource? OriginalSource { get; set; } // Оригінал
        public BitmapSource? Source { get; set; }         // Відображення (з ефектами)
        
        public double RotationAngle { get; set; } = 0;
        public Color Color { get; set; } = Colors.White;

        // Налаштування ефектів
        public bool IsGrayscale { get; set; }
        public bool IsSepia { get; set; }
        public bool IsInverted { get; set; }
        public int Brightness { get; set; } = 0;

        public virtual bool IsGroup => false;

        public virtual GraphicItem Clone()
        {
            return new GraphicItem
            {
                X = this.X + 20,
                Y = this.Y + 20,
                Width = this.Width,
                Height = this.Height,
                RotationAngle = this.RotationAngle,
                Color = this.Color,
                IsGrayscale = this.IsGrayscale,
                IsSepia = this.IsSepia,
                IsInverted = this.IsInverted,
                Brightness = this.Brightness,
                OriginalSource = this.OriginalSource?.Clone(),
                Source = this.Source?.Clone()
            };
        }
    }

    // Група шарів (Composite)
    public class GroupItem : GraphicItem
    {
        public List<GraphicItem> Children { get; set; } = new List<GraphicItem>();
        public override bool IsGroup => true;

        public void Add(GraphicItem item) => Children.Add(item);

        public override GraphicItem Clone()
        {
            var groupClone = new GroupItem
            {
                X = this.X + 20,
                Y = this.Y + 20,
                Width = this.Width,
                Height = this.Height,
                RotationAngle = this.RotationAngle
            };
            foreach (var child in Children) groupClone.Add(child.Clone());
            return groupClone;
        }
    }
}