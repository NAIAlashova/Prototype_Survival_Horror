using Godot;
using System;

[GlobalClass]
public partial class Door : Node3D, IInteractable, IDamageable
{
    [Export]
    protected float Health = 50f;
    [Export]
    protected AnimationPlayer animationPlayer;
    protected bool isOpen = false;
    protected bool isDestroyed = false;


    public bool CanTakeDamage ()
    {
        return (!isDestroyed);
    }
    
    // Запуск анимации закрытия/открытия двери
    public virtual void Interactive()
    {
        if (isDestroyed)
        {
            GD.Print("Door is destroyed and cannot be interacted with");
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

    // Нанесение урона двери
    public void ReceiveDamage (float damage)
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

    // Запуск анимации разрушения и запрет на дальнейшие взаимодействия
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
