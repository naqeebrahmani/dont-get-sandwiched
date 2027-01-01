using Godot;
using System;

public partial class Scenario1 : Node3D
{
    //walls
    private RigidBody3D leftWall;
    private RigidBody3D rightWall;
    [Export] private float wallSpeed = 0.08f;

    private bool moveWalls = true;
    private bool wallsMoving = false;


    //player
    private Player player;


    public override void _Ready()
    {
        leftWall = GetNode<RigidBody3D>("Level/Walls/SideWall1");
        rightWall = GetNode<RigidBody3D>("Level/Walls/SideWall2");

        //getting the player
        player = GetNode<Player>("Player");
    }

    public override void _Process(double delta)
    {
        
        if(moveWalls && !wallsMoving)
        {
            leftWall.LinearVelocity = new Vector3(0, 0, wallSpeed);
            rightWall.LinearVelocity = new Vector3(0, 0, -wallSpeed);
            wallsMoving = true;
        }

        GD.Print(player.Position);

    }

    
    
}
