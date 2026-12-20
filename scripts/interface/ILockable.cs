using Godot;
using System;

public interface ILockable : IInteractable
{
    bool OnLock(Godot.Collections.Array<Node> inventory);
}
