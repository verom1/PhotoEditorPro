namespace ImageEditor.Core.Entities
{
    public abstract class GraphicComponent
    {
        public int Id { get; set; }
        // Ініціалізуємо ім'я
        public string Name { get; set; } = "Unnamed Layer";
        public bool IsVisible { get; set; } = true;
        public double X { get; set; }
        public double Y { get; set; }
        
        public int ProjectId { get; set; }
        // Проєкт може бути null під час створення, тому ставимо ?
        public Project? Project { get; set; }
    }

    public class ImageLayer : GraphicComponent
    {
        // Шлях може бути null, якщо ми ще не зберегли файл
        public string? ImageSourcePath { get; set; } 
        public double Opacity { get; set; } = 1.0;
    }
}