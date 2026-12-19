using Godot;
using System;
using System.Runtime.CompilerServices;

[GlobalClass]
public partial class Enemy : CharacterBody3D, IDamageable
{
    [Export]
    private MoveComponent moveComponent;

    private Vector3 _pos;
    private Node collider; 
    public override void _PhysicsProcess(double delta)
    {
        _pos = Position;
        if (moveComponent != null)
        {
            moveComponent._PhysicsProcess(delta);
        }
    }

    // Наследуемый интерфейс IDamageable, который уменьшает скорость в MoveComponent.
    public void ReceiveDamage (float damage) 
    {
        moveComponent.Slowdown();
        GD.Print($"{Name} received is slowed down.");
    }

    public bool CanTakeDamage()
    {
        return true;
    }
}
