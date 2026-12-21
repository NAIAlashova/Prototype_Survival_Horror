using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    protected CharacterBody3D parentNode;
    [Export]
    protected float Speed {set; get;} = 1f;
    private Node3D Target;
    [Export]
    private VisibleComponent visibleComponent;
    private Timer timerSlow;
    [Export(PropertyHint.Range, "0.1,120,0.1,or_greater")]
    private double SlowDuration = 20.0;
    private bool isSlowed {set; get;} = false;
    private bool isAntiSlowed = false;
    [Export]
    private Marker3D[] markerTarget;

    public override void _Ready()
    {
      parentNode = GetParent<CharacterBody3D>();  
    }

    public override void _PhysicsProcess(double delta)
    {
        // После таймера восстанавливаем скорость и удаляем таймер.
        if (isSlowed && timerSlow != null)
        {
            if (timerSlow.IsStopped() & isAntiSlowed)
            {
                Speed = Speed * 4;
                isSlowed = false;
                timerSlow.QueueFree();
                timerSlow = null;
                isAntiSlowed = false;
            }
        }
        // Запрашиваем новую цель, если прежняя недействительна.
        if (!IsInstanceValid(Target) || (visibleComponent.VerificationTarget(Target)))
        {
            Target = visibleComponent.GetTarget();
        }
        _Move((float)delta);
    }

    private Marker3D _markerTarget;
    private void _Move(float delta)
    {
        // Задаём скорость движения к объекту цели.
        if (IsInstanceValid(Target) && !(visibleComponent.VerificationTarget(Target))) 
        {
            Vector3 _velocity = Target.Position - parentNode.Position;
            _velocity.Y = 0f;
            parentNode.Velocity = _velocity.Normalized() * Speed;
        }
        // Если цели нет, движемся по точкам маркерам
        else
        {
            if (IsInstanceValid(_markerTarget))
            {
                Vector3 direction = _markerTarget.GlobalPosition - parentNode.GlobalPosition;
                direction.Y = 0f;
                // Если враг уже находится рядом с данным маркером, то запрашивается новый маркер.
                if (direction.LengthSquared() < 1f)
                {
                    _markerTarget = GetMarkers();
                }
            }
            else
            {
                _markerTarget = GetMarkers();
            }
            Vector3 _velocity = _markerTarget.Position - parentNode.Position;
            _velocity.Y = 0f;
            parentNode.Velocity= _velocity.Normalized() * Speed;
        }
        parentNode.MoveAndSlide();
    }

    // Получение нового маркера из списка через генерацию рандомного числа.
    private Marker3D GetMarkers()
    {
        int index = GD.RandRange(0, markerTarget.Length - 1);
        _markerTarget = markerTarget[index];
        Vector3 direction = _markerTarget.GlobalPosition - parentNode.GlobalPosition;
        direction.Y = 0f;
        if (direction.LengthSquared() < 1f)
        {
            if (index == markerTarget.Length - 1)
            {
                index = 0;
            }
            else
            {
                index++;
            }
            _markerTarget = markerTarget[index];
        }
        GD.Print("Enemy is moving towards marker: " + _markerTarget.Name);
        return _markerTarget;
    }

    // Замедляет родителя в четыре раза на 20 секунд.
    public virtual void Slowdown()
    {
        if (!isSlowed)
        {
            isSlowed = true;
            Speed = Speed / 4;
            timerSlow = new Timer();
            timerSlow.WaitTime = SlowDuration;
            timerSlow.OneShot = true;
            AddChild(timerSlow);
            timerSlow.Start();
            isAntiSlowed = true;
            GD.Print("Enemy slowed down for " + SlowDuration + " seconds");
        }
    }
}
