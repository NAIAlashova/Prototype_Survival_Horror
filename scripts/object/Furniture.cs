using Godot;
using System;

[GlobalClass]
public partial class Furniture : StaticBody3D, IDamageable
{
    [Export]
    private float Health = 10f;
    [Export]
    private AnimationPlayer animationPlayer;
    private bool isDestroyed = false;
    
    public bool CanTakeDamage ()
    {
        return (!isDestroyed);
    }
    
    // Нанесение урона
    public void ReceiveDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Die();
        }
        else
        {
            animationPlayer.Play("Hit");
        }
    }

    // Запуск анимации разрушения объекта и запрет на дольнейшие взаимодействия
    public void Die ()
    {
        if (isDestroyed)
        {
            GD.Print("Door is already destroyed");
            return;
        }
        animationPlayer.Play("Destroy");
        isDestroyed = true;
    }
}
