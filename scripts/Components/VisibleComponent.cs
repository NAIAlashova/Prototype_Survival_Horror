using Godot;
using System;

[GlobalClass]
public partial class VisibleComponent : Area3D
{
    private Node3D parentNode;
    private Node3D currentTarget;
    [Export]
    private RayCast3D rayCast;
    
    // Сохраняет башню, для которой ищет цели.
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
    }

    // Выбирает ближайшего противника среди тел в области.
    public Node3D GetTarget()
    {
        // Перебираем тела внутри области обнаружения.
        foreach (var item in GetOverlappingBodies())
        {
            // Поворачиваем луч к цели и проверяем, что первый объект пересечения с лучов - это цель.
            rayCast.TargetPosition = rayCast.ToLocal(item.GlobalPosition);
            rayCast.ForceRaycastUpdate();
            if (rayCast.IsColliding() && rayCast.GetCollider() == item)
            {
                if (item is IDamageable || item is Player)
                {
                    if (IsInstanceValid(currentTarget))
                    {
                        // Сравниваем расстояния с последующими подходящими телами и сохраняем ближайшую.
                        if ((item.Position.DistanceTo(parentNode.Position) < currentTarget.Position.DistanceTo(parentNode.Position)) && (currentTarget is IDamageable))
                        {
                            if (item is IDamageable damageable)
                            {
                                if (damageable.CanTakeDamage())
                                {
                                    currentTarget = item;
                                }
                            }
                            else 
                            {
                                currentTarget = item;
                            }
                        }
                    }
                    else
                    {
                        currentTarget = item;
                    }
                }
            }
        }
        return currentTarget;
    }

    // Возвращает true, если цели не существует.
    // Возвращает true, если цель заблокирована препятствием.
    // Возвращает false, если цель доступна.
    public bool VerificationTarget(Node3D checkingTarget)
    {
        if (IsInstanceValid(checkingTarget))
        {
            rayCast.TargetPosition = rayCast.ToLocal(checkingTarget.GlobalPosition);
            rayCast.ForceRaycastUpdate();
            if (rayCast.IsColliding() && rayCast.GetCollider() != checkingTarget)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return true;
        }
    }
}