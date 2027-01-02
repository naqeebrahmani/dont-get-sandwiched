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
    private Area3D playerArea3D;


    public override void _Ready()
    {
        leftWall = GetNode<RigidBody3D>("Level/Walls/SideWall1");
        rightWall = GetNode<RigidBody3D>("Level/Walls/SideWall2");

        //getting the player
        player = GetNode<Player>("Player");
        playerArea3D = GetNode<Area3D>("Player/Area3D");
    }

    public override void _Process(double delta)
    {
        
        if(moveWalls && !wallsMoving)
        {
            leftWall.LinearVelocity = new Vector3(0, 0, wallSpeed);
            rightWall.LinearVelocity = new Vector3(0, 0, -wallSpeed);
            wallsMoving = true;
        }

        
        //checking if the player is colliding with both walls 

        var bodiesOverlappingPlayer = playerArea3D.GetOverlappingBodies();
        foreach (Node3D body in bodiesOverlappingPlayer)
        {
            if (body.Name == "SideWall1")
            {
                foreach (Node3D b in bodiesOverlappingPlayer)
                {
                    if (b.Name == "SideWall2")
                    {
                        player.dead = true;
                    }
                }
            }
        }

    }

    
    
}
