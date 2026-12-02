using Godot;
using System;
using System.Runtime.CompilerServices;

[GlobalClass]
public partial class Enemy : CharacterBody3D, IDamageable
{
    [Export]
    private float health = 100f;
    private RayCast3D rayCast;
    [Export]
    private bool isProcess = false;
    private Vector3[] stopPosition = [new Vector3(6.458f, 0f, 8.515f), new Vector3(6.458f, 0f, -1.626f)];

    public override void _Ready()
    {
        rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
    }

    private Vector3 _pos;
    private Node collider; 
    public override void _PhysicsProcess(double delta)
    {
        if (isProcess)
        {
            Velocity = new Vector3(10f, 0f, 0f);
            MoveAndSlide();
            _pos = Position;
            foreach (Vector3 item in stopPosition)
            {
                if (_pos == item)
                {
                    isProcess = false;
                    RotateY(Mathf.DegToRad(180f));
                }
            }
            rayCast.ForceRaycastUpdate();
            collider = rayCast.GetCollider() as Node;
            if (collider != null)
            {
                if (collider is IDamageable d)
                {
                    TakeDamage(d);
                }
            }
        }
    }

    private void TakeDamage(IDamageable damageable)
    {
        damageable.ReceiveDamage(10f);
    }

    // Восприятие звука.
    public void _on_audio_area_3d_body_entered(Node3D body)
    {
        var audio = body.GetNodeOrNull<AudioStreamPlayer3D>("AudioStreamPlayer3D");

        if (audio != null && audio.IsPlaying())
        {
            isProcess = true;
        }
    }

    public void _on_damage_area_3d_body_entered(Node3D body)
    {
        if (body.IsInGroup("Allies"))
        {
            isProcess = true;
            // Как наносить урон игроку?
        }
    }

    // Я сделала врага смертным и дала наследуемый интерфейс IDamageable, чтобы игрок мог наносить ему урон.
    void ReceiveDamage (float damage) 
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die ()
    {
        GD.Print("Enemy died");
        QueueFree();
    }
}
