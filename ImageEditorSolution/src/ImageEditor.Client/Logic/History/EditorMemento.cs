using System.Collections.Generic;
using System.Linq;

namespace ImageEditor.Client.Logic.History
{
    // Memento: Знімок стану редактора
    public class EditorMemento
    {
        public List<GraphicItem> Items { get; }

        public EditorMemento(List<GraphicItem> items)
        {
            // Важливо! Ми копіюємо список і клонуємо кожен елемент,
            // щоб зміни в майбутньому не міняли цей знімок (Deep Copy).
            Items = items.Select(i => i.Clone()).ToList();
        }
    }
}