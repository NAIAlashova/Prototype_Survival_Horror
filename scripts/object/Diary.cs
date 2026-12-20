using Godot;
using System;

[GlobalClass]
public partial class Diary : Book, IReadable, ILockable
{
    private bool isLocked = true;
    [Export]
    private Node Key;

    // Чтение текста книги через Label.Visible
    public override void Open()
    {
        if (isLocked)
        {
            GD.Print("Diary is locked. You need a key to open it.");
            return;
        }
        base.Open();
    }
    // Возвращает, возможно ли открыть книгу в зависимости от наличия ключа в инвентаре
    public bool OnLock(Godot.Collections.Array<Node> inventory)
    {
        if (!isLocked)
            return true;
        foreach (Node item in inventory)
        {
            if (item == Key)
            {
                isLocked = false;
                GD.Print("Diary unlocked");
                return true;
            }
        }
        return false;
    }
}
