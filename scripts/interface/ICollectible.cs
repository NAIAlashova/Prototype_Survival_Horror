using Godot;
using System;

public interface ICollectible : IInteractable
{
    void OnCollect() {}
}
