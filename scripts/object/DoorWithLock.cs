using Godot;
using System;

[GlobalClass]
public partial class DoorWithLock : Door, ILockable
{
    [Export]
    private Node Key;
    private bool isLocked = true;
    
    // Запуск анимации закрытия/открытия двери
    public override void Interactive()
    {
        if (isDestroyed)
        {
            GD.Print("Door is destroyed and cannot be interacted with");
            return;
        }
        if (isLocked)
        {
            GD.Print("Door is locked. You need a key to open it.");
            return;
        }
        GD.Print("Interacted");
        if (isOpen)
        {
            animationPlayer.PlayBackwards("Open");
            isOpen = false;
        }
        else
        {
            animationPlayer.Play("Open");
            isOpen = true;
        }
    }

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
