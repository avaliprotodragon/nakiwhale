using Godot;
using System;

public partial class Idle : Motion
{
    public override void enter()
    {
        GD.Print(Name);
        
    }
}
