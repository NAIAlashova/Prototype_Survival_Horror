using Godot;
using System;

[GlobalClass]
public partial class Key : Area3D, ICollectible
{
    private bool isCollected = false;

    public void Interactive() {}

    public void OnCollect()
    {
        if (!isCollected)
        {
            Visible = false;
            CollisionLayer = 0;
            isCollected = true;
        }
    }
}
