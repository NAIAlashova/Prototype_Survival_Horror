using Godot;
using System;

[GlobalClass]
public partial class Note : Area3D, IReadable, ICollectible
{
    [Export]
    private string Text;
    private string ItemName;
    [Export]
    private CanvasLayer canvasLayer;
    private bool isReading = false;
    [Export]
    private Label label;
    private bool isCollected = false;

    public override void _Ready()
    {
        // Задание текста записки
        if (canvasLayer != null)
        {
            canvasLayer.Visible = false;
            canvasLayer.GetNode<RichTextLabel>("RichTextLabel").Text = Text;
        }
    }

    public void Interactive() {}

    // Чтение записки чезе label
    public void Open()
    {
        if (canvasLayer != null)
        {
            if (isReading == false)
            {
                if (canvasLayer.Visible == false)
                {
                    canvasLayer.Visible = true;
                }
                isReading = true;
            }
        }
        else
        {
            GD.Print("CanvasLayer non-existent");
        }
    }
    public void Close()
    {
        if (canvasLayer != null)
        {
            if (canvasLayer.Visible)
            {
                canvasLayer.Visible = false;
                isReading = false;
            }
        }
    }

    // Удаляем записке вид и коллизию
    // Я сделела так костыльно, потому что удаление записки со сцены идаляло её и из инвенторя
    public void OnCollect()
    {
        if (!isReading && !isCollected)
        {
            Visible = false;
            CollisionLayer = 0;
            isCollected = true;
        }
        else
        {
            GD.Print("You need to read the note first");
        }
    }
}
