using System.Collections.Generic;

namespace ImageEditor.Client.Logic.History
{
    // Caretaker: Керує стеком знімків (Undo/Redo)
    public class HistoryManager
    {
        private readonly Stack<EditorMemento> _undoStack = new Stack<EditorMemento>();
        private readonly Stack<EditorMemento> _redoStack = new Stack<EditorMemento>();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        // Зберегти новий стан (очищає стек Redo, бо історія пішла новим шляхом)
        public void PushState(EditorMemento memento)
        {
            _undoStack.Push(memento);
            _redoStack.Clear(); 
        }

        // Скасувати (Undo)
        public EditorMemento? Undo(EditorMemento currentForRedo)
        {
            if (!CanUndo) return null;

            // Поточний стан зберігаємо в Redo, щоб можна було повернутися
            _redoStack.Push(currentForRedo);

            return _undoStack.Pop();
        }

        // Повернути (Redo)
        public EditorMemento? Redo(EditorMemento currentForUndo)
        {
            if (!CanRedo) return null;

            // Поточний стан зберігаємо в Undo
            _undoStack.Push(currentForUndo);

            return _redoStack.Pop();
        }
    }
}