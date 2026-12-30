using Godot;
using System;

public partial class Menu : Node2D
{

	Camera2D cam;

	private float camMoveSpeed = 0.0335f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		cam = GetNode<Camera2D>("Camera2D");
		GD.Print(Global.sensitivity);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouse)
		{
			cam.Position = new Vector2(cam.Position.X + mouse.Relative.X * camMoveSpeed, cam.Position.Y + mouse.Relative.Y * camMoveSpeed);
		}
    }

	public void OnPlay()
	{
		GetTree().ChangeSceneToFile("scenes/scenarios.tscn");
	}


}
