using Godot;
using System;
using System.Runtime.CompilerServices;

[GlobalClass]
public partial class Enemy : CharacterBody3D, IDamageable
{
    [Export]
    private MoveComponent moveComponent;
    [Export] 
    private MeshInstance3D _mesh;
    private BaseMaterial3D _material;

    public override void _Ready()
    {
        _material = _mesh.GetActiveMaterial(0) as BaseMaterial3D;
        SetAlwaysVisible();
    }

    // Включает видимость Призрака сквозь стены.
    public void SetAlwaysVisible()
    {
        if (_material != null)
        {
            _material.NoDepthTest = true;
        }
    }

    // Возвращает обычную видимость Призрака.
    public void SetHidden()
    {
        if (_material != null)
        {
            _material.NoDepthTest = false;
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
