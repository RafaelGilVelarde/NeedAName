using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class ChangeSceneResource : Resource
{
    [Export] public Vector2 Position;
    [Export] public int Scene, PlayerZIndex;
    [Export] public Areas Area;
    [Export] public Array<int> LayerOn, MaskOn;
    [Export] public Color TransitionColor;
}
