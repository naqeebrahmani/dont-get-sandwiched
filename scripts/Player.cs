using Godot;
using System;

public partial class Player : CharacterBody3D
{

    public bool dead = false;
    private bool showingDeathScreen = false;

    [Export] float speed = 2.0f;
    [Export] float sprintSpeed = 3.0f;
    [Export] float jumpForce = 50.0f;
    [Export] float sensitivity = 1.0f;

    private bool sliding = false;

    private AudioStreamPlayer audioStream;

    private Camera3D camera;


    public override void _Ready()
    {
       camera = GetNode<Camera3D>("Camera");
       audioStream = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
       Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!dead)
        {

            //checking if the player is in the void because they shouldn't be there
            if (Position.Y < -10)
            {
                dead = true;
            }



            if(Velocity.Y == 0 && !sliding)
            {
                Vector3 input = new Vector3(0, 0, 0);

                if (Input.IsActionPressed("move_forward"))
                {
                    input.Z -= 1;
                }
                if (Input.IsActionPressed("move_left"))
                {
                    input.X -= 1;
                }
                if (Input.IsActionPressed("move_backward"))
                {
                    input.Z += 1;
                }
                if (Input.IsActionPressed("move_right"))
                {
                    input.X += 1;
                }

                input = input.Normalized();

                Vector3 dir = input.Rotated(Vector3.Up, Rotation.Y);
                
                Velocity = dir * (Input.IsActionPressed("sprint") ? sprintSpeed : speed);
            }

            //walk sound
            if(Velocity.X != 0 && Velocity.Z != 0 && !audioStream.Playing && !sliding)
            {
                audioStream.Play();
            }
            else if(Velocity.X == 0 && Velocity.Z == 0 && audioStream.Playing)
            {
                audioStream.Stop();
            }

            if(Velocity.X != 0 && Velocity.Z != 0)
            {
                if (Input.IsActionPressed("sprint"))
                {
                    audioStream.PitchScale = 1.5f;
                }
                else
                {
                    audioStream.PitchScale = 1.0f;
                }
            }


            //slide
            if (Input.IsActionPressed("sprint") && Input.IsActionPressed("crouch") && !sliding)
            {
                GetNode<AnimationPlayer>("AnimationPlayer").Play("slide");
                GetNode<CollisionShape3D>("Collision").Disabled = true;

                audioStream.Stop();


                Velocity = new Vector3(Velocity.X * 1.5f, Velocity.Y * 1.5f, Velocity.Z * 1.5f);


                sliding = true;
            }

            if (sliding)
            {
                if (GetNode<AnimationPlayer>("AnimationPlayer").CurrentAnimation != "slide")
                {
                    GetNode<CollisionShape3D>("Collision").Disabled = false;
                    sliding = false;
                }
            }


            //gravity
            if (!IsOnFloor())
            {
                Velocity += GetGravity() * 0.2f; //multiplying with 0.2 because the player was falling really fast otherwise
            }

            //jump
            if (Input.IsActionJustPressed("jump") && IsOnFloor() && !sliding)
            {
                Velocity = new Vector3(Velocity.X, jumpForce, Velocity.Z);

                //pausing walk audio
                audioStream.Stop();
            }
            
            
            MoveAndSlide();

        }
        else
        {
            //the code in the if statement should only run once thats why i have if (!showingDeathScreen)
            if (!showingDeathScreen)
            {
                //stopping walk sound
                audioStream.Stop();
                //displaying the death screen
                GetNode<CanvasLayer>("DeathScreen").Show();
                GetNode<AudioStreamPlayer>("DeathScreen/AudioStreamPlayer").Play();   

                showingDeathScreen = true;
            }


            //Press enter to continue code

            if (Input.IsActionPressed("enter"))
            {
                GetTree().ChangeSceneToFile("scenes/scenarios.tscn");
            }


        }


    }

    public override void _UnhandledInput(InputEvent @event)
    {
        //rotating player and camera
        if(@event is InputEventMouseMotion mouse && Input.MouseMode != Input.MouseModeEnum.Visible)
        {
            RotationDegrees = new Vector3(RotationDegrees.X, RotationDegrees.Y + mouse.Relative.X * sensitivity * -1, RotationDegrees.Z);

            camera.RotationDegrees = new Vector3(Mathf.Clamp(camera.RotationDegrees.X + mouse.Relative.Y * sensitivity * -1, -90, 90), camera.RotationDegrees.Y, camera.RotationDegrees.Z);

        }

        if(@event is InputEventKey key)
        {
            //for enabling cursor
            if(key.Keycode == Key.Escape)
            {
                Input.MouseMode = Input.MouseModeEnum.Visible;
            }
            else
            {
                Input.MouseMode = Input.MouseModeEnum.Captured;
            }
        }

    }





}
