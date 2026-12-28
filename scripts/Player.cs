using Godot;
using System;

public partial class Player : CharacterBody3D
{

    [Export] float speed = 2.0f;
    [Export] float sensitivity = 1.0f;


    private Camera3D camera;


    public override void _Ready()
    {
       camera = GetNode<Camera3D>("Camera");
       Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 input = new Vector3(0, 0, 0);

        if (Input.IsActionPressed("w"))
        {
            input.Z -= 1;
        }
        if (Input.IsActionPressed("a"))
        {
            input.X -= 1;
        }
        if (Input.IsActionPressed("s"))
        {
            input.Z += 1;
        }
        if (Input.IsActionPressed("d"))
        {
            input.X += 1;
        }

        input = input.Normalized();

        Vector3 dir = input.Rotated(Vector3.Up, Rotation.Y);
        
        Velocity = dir * speed;

        
        MoveAndSlide();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        //rotating player and camera
        if(@event is InputEventMouseMotion mouse)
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
