using Godot;
using System;

[GlobalClass]
public partial class AttackedComponent : Node
{
    protected CharacterBody3D parentNode;
    private Node3D Target;
    [Export]
    private VisibleComponent visibleComponent;


    // Сохраняет ссылку на перемещаемую башню.
    public override void _Ready()
    {
      parentNode = GetParent<CharacterBody3D>();  
    }

    public override void _PhysicsProcess(double delta)
    {
        // Запрашиваем новую цель, если прежняя недействительна.
        if (!IsInstanceValid(Target))
        {
            Target = visibleComponent.GetTarget();
        }
        else if (Target is IDamageable damageable)
        {
            if (!(damageable.CanTakeDamage()))
            {
                Target = visibleComponent.GetTarget();
            }
        }
        _Attack();
    }

    private void _Attack()
    {
        // Вызываем метод TakeDamage у цели, если она реализует интерфейс IDamageable.
        if (IsInstanceValid(Target) && Target is IDamageable damageable) 
        {
            if (Target is Player)
            {
                Vector3 direction = Target.GlobalPosition - parentNode.GlobalPosition;
                direction.Y = 0f;
                if (direction.Length() > 1f)
                {
                    return;
                }
            }
            TakeDamage(damageable);
        }
    }

    private void TakeDamage(IDamageable damageable)
    {
        damageable.ReceiveDamage(10f);
    }
}
