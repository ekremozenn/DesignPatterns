using System.Text;

namespace DesignPatterns.Behavioral.Command;

/// <summary>Receiver.</summary>
public sealed class TextDocument
{
    public StringBuilder Text { get; } = new();
    public override string ToString() => Text.ToString();
}

/// <summary>Command: an action as an object, so it can be queued, logged and undone.</summary>
public interface IEditorCommand
{
    void Execute();
    void Undo();
}

public sealed class InsertTextCommand(TextDocument document, int position, string text) : IEditorCommand
{
    public void Execute() => document.Text.Insert(position, text);
    public void Undo() => document.Text.Remove(position, text.Length);
}

public sealed class DeleteTextCommand(TextDocument document, int position, int length) : IEditorCommand
{
    private string _deleted = string.Empty;

    public void Execute()
    {
        _deleted = document.Text.ToString(position, length);
        document.Text.Remove(position, length);
    }

    public void Undo() => document.Text.Insert(position, _deleted);
}

/// <summary>Invoker: runs commands and keeps the undo/redo history.</summary>
public sealed class Editor
{
    private readonly Stack<IEditorCommand> _undo = new();
    private readonly Stack<IEditorCommand> _redo = new();

    public TextDocument Document { get; } = new();

    public void Run(IEditorCommand command)
    {
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public void Type(string text) => Run(new InsertTextCommand(Document, Document.Text.Length, text));
    public void Delete(int position, int length) => Run(new DeleteTextCommand(Document, position, length));

    public bool Undo()
    {
        if (!_undo.TryPop(out var command)) return false;
        command.Undo();
        _redo.Push(command);
        return true;
    }

    public bool Redo()
    {
        if (!_redo.TryPop(out var command)) return false;
        command.Execute();
        _undo.Push(command);
        return true;
    }
}
