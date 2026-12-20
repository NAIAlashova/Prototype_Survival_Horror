using Godot;
using System;

[GlobalClass]
public partial class Book : Area3D, IReadable
{
    [Export]
    private string TextStr1;
    [Export]
    private RichTextLabel Str1;
    [Export]
    private string TextStr2;
    [Export]
    private RichTextLabel Str2;
    private string ItemName;
    [Export]
    protected CanvasLayer canvasLayer;
    private bool isReading = false;

    // Задание текста книге
    public override void _Ready()
    {
        if (Str1 != null)
        {
            Str1.Text = TextStr1;
        }
        if (Str2 != null)
        {
            Str2.Text = TextStr2;
        }
    }

    public void Interactive() {}

    // Чтение текста книги через Label.Visible
    public virtual void Open()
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
            }
            isReading = false;
        }
    }
}
