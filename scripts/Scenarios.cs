using Godot;
using System;

public partial class Scenarios : Node2D
{
    Camera2D cam;
	private float camMoveSpeed = 0.0335f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		cam = GetNode<Camera2D>("Camera2D");
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouse)
		{
			cam.Position = new Vector2(cam.Position.X + mouse.Relative.X * camMoveSpeed, cam.Position.Y + mouse.Relative.Y * camMoveSpeed);
		}
    }

	
	public void OnStartScenario1()
	{
		GetTree().ChangeSceneToFile("scenes/scenario1.tscn");
	}


    public void OnReturn()
    {
        GetTree().ChangeSceneToFile("scenes/menu.tscn");
    }

}
