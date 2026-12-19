using Godot;
using System;

// Замена HealthComponent на интерфейс
public interface IDamageable : IInteractable
{
    void ReceiveDamage (float damage) {}
    void Die () {}
    bool CanTakeDamage ();
}
