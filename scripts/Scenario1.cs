using Godot;
using System;

public partial class Scenario1 : Node3D
{
    //walls
    private RigidBody3D leftWall;
    private RigidBody3D rightWall;
    [Export] private float wallSpeed = 0.08f;

    private bool moveWalls = false;
    private bool wallsMoving = false;


    //player
    private Player player;
    private bool playerCanDie = true;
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


        //stopping the walls if they're near the center
        //checking only the position of one wall because they have the same velocity
        if (leftWall.Position.DistanceTo(new Vector3(0, 0, 0)) < 0.5)
        {
            leftWall.LinearVelocity = new Vector3(0, 0, 0);
            rightWall.LinearVelocity = new Vector3(0, 0, 0);
            wallsMoving = false;
            moveWalls = false;

        }

        //changing the variable playerCanDie
        if (leftWall.Position.DistanceTo(new Vector3(0, 0, 0)) < 0.85)
        {
            playerCanDie = false;
        }


        //checking if the player is colliding with both walls 

        if (playerCanDie)
        {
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


    public void OnStartBodyEntered(Node3D body)
    {
        if (!moveWalls)
        {
            //this will start moving the walls
            moveWalls = true;

            //closing the wall behind the player so they can't go back
            GetNode<CsgBox3D>("Level/Spawn/Walls/FrontWall/FrontWall2").Hide();
            GetNode<AudioStreamPlayer3D>("Level/Start/AudioStreamPlayer3D").Play();            
        }

    }
    
    
}
