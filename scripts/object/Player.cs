using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D, IDamageable
{
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export]
    private float Speed = 5.0f;
    [Export]
    private float MouseSensitivity = 0.002f;
    [Export]
    private float damage = 10f;
    [Export]
    private Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>();
    private Label labelItemsNumber1;
    private Label labelItemsNumber2;
    private Label label;
    private RayCast3D rayCast;
    private Node collider; 
    private IInteractable iInteractable;
    private bool isReading = false;
    private bool _isGameOver = false;
    private Timer timer;

    public override void _Ready()
    {
        // Захватывает движения мыши
        Input.MouseMode = Input.MouseModeEnum.Captured;

        // Захватывает Labels, связанные с интерфейсами игрока.
        label = GetNode<Label>("CanvasLayer/CameraLabel");
        rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        labelItemsNumber1 = GetNode<Label>("CanvasLayer/LabelItemsNumber");
        labelItemsNumber2 = GetNode<Label>("CanvasLayer/LabelItemsNumber2");

        inventoryChanged();
    }

    // Обработка движения
    public override void _PhysicsProcess(double delta)
    {
        // В случае, если игра завершена, тогда прекращаем обработку движения.
        if (_isGameOver)
        {
            return;
        }

        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;
        
        // Не двигается во время чтения
        if (isReading)
        {
            velocity = Vector3.Zero;
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        // Анализ завершения игры и выхода из нее через таймер.
        if (_isGameOver && timer != null && timer.IsStopped() == true)
        {
            GetTree().Quit();
        }
        else if (_isGameOver)
        {
            return;
        }

        // Луч зрения
        rayCast.ForceRaycastUpdate();
        collider = rayCast.GetCollider() as Node;

        // Заново определяем объект под прицелом каждый кадр.
        iInteractable = null;
        if (!_isGameOver)
        {
            label.Text = "";
        }

        //Проверка на интерактивность объекта
        if (collider != null)
        {
            if (collider is IInteractable i)
            {
                if (collider is Enemy)
                {
                    label.Text = $"Press 'ЛКМ' to take slow down {collider.Name}";
                }
                else if (collider is Player)
                {
                    collider = null;
                }
                else
                {
                    label.Text = $"Press 'E' to interact with {collider.Name}";
                }
                iInteractable = i;
            }
            else
            {
                iInteractable = collider.GetParentOfType<IInteractable>();
                if (iInteractable != null && iInteractable is Door)
                {
                    label.Text = $"Press 'E' to interact with door.";
                }
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        // Вращение игрока
        if (isReading == false)
        {
            if (@event is InputEventMouseMotion mouseMotion)
            {
                RotateY(-mouseMotion.Relative.X * MouseSensitivity);

                Camera3D camera = GetNode<Camera3D>("Camera3D");
                camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
                Vector3 cameraRotation = camera.Rotation;
                cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
                camera.Rotation = cameraRotation;
            }
        }
        
        // Выход
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
        
        if (iInteractable != null)
        {
            Node3D node = iInteractable as Node3D;
            // Реализация атаки и интеракций
            if (@event.IsActionPressed("interact"))
            {
                GD.Print("Attempting to interact");
                iInteractable.Interactive();

                // Открывает или закрывает объект с интерфейсом чтения, в зависимости от текущего состояния
                if (iInteractable is IReadable r)
                {
                    if (isReading)
                    {
                        r.Close();
                        isReading = false;
                    }
                    else
                    {
                        // Анализируем, может ли игрок открыть объект с интерфейсом ILockable, если он реализован.
                        if (r is ILockable lockable && !lockable.OnLock(Inventory))
                        {
                            GD.Print($"Cannot open the object. It may be locked.");
                            return;
                        }
                        r.Open();
                        isReading = true;
                    }
                }

                // Собирает объект с интерфейсом, позволяющем собирать объекты
                if (iInteractable is ICollectible c) 
                {
                    Node cAsNode = c as Node;
                    if (!isReading && !Inventory.Contains(cAsNode))
                    {
                        Inventory.Add(cAsNode);
                        c.OnCollect();
                        inventoryChanged();
                    }
                    else
                    {
                        GD.Print("Cannot collect while reading");
                    }
                }

                // Открывает объект с интерфейсом ILockable, если он реализован.
                if (iInteractable is ILockable l)
                {
                    if (l.OnLock(Inventory))
                    {
                        GD.Print($"Open the object.");
                    }
                }
            }

            // Урон по объекту наносится отельным действием через соответствующий интерфейс.
            if (@event.IsActionPressed("attack"))
            {            
                if (iInteractable is IDamageable d)
                {
                    d.ReceiveDamage(damage);
                    GD.Print($"Dealt damage to {collider.Name}");
                }
            }
        }
    }

    // Метод по обновлению информации о собраных ключах и записках.
    // Это мой способ реализовать возможность проверять инвентарь.
    private void inventoryChanged()
    {
        int collectedNotes = 0;
        int collectedKeys = 0;
        foreach (Node item in Inventory)
        {
            if (item is Key)
            {
                collectedKeys++;
            }
            else if (item is Note)
            {
                collectedNotes++;
                TryWin(collectedNotes);
            }
        }
        labelItemsNumber1.Text = collectedNotes.ToString();
        labelItemsNumber2.Text = collectedKeys.ToString();
    }

    // Проверка условия победы
    private void TryWin(int collectedNotes)
    {
        if (collectedNotes == 8)
        {
            Win();
        }
    }

    public void Win()
    {
        label.Text = $"You win!";
        GD.Print($"You win!");
        Die();
    }

    // Поскольку урон игроку может нанести только призкак, контакт с которым является услоием поражения, то этот метод реализует логику поражения.
    public void ReceiveDamage (float damage)
    {
        GD.Print($"Player has died.");
        label.Text = $"You lose!";
        Die();
    }

    // Смерть игрока и конец игры. Используется и при победе, и при поражении.
    public void Die ()
    {
        Enemy enemy = GetNode<Enemy>("../Enemy");
        enemy.QueueFree();
        timer = new Timer();
        timer.WaitTime = 3.0f;
        timer.OneShot = true;
        AddChild(timer);
        timer.Start();
        _isGameOver = true;
    }
    public bool CanTakeDamage ()
    {
        return true;
    }
}
