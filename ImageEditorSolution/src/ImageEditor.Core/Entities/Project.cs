using System;
using System.Collections.Generic;

namespace ImageEditor.Core.Entities
{
    public class Project
    {
        public int Id { get; set; }
        // Виправляємо warning
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
        
        public int UserId { get; set; }
        
        public List<GraphicComponent> Layers { get; set; } = new List<GraphicComponent>();
    }
}