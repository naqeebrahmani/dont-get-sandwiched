using Godot;
using System;

public partial class Settings : Node2D
{

	Camera2D cam;
	private float camMoveSpeed = 0.0335f;

    private HSlider slider;
    private LineEdit sensTextBox;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		cam = GetNode<Camera2D>("Camera2D");

        slider = GetNode<HSlider>("Sensitivity/SensSlider");
        sensTextBox = GetNode<LineEdit>("Sensitivity/LineEdit");

        slider.Value = Global.sensitivity;
        sensTextBox.Text = Convert.ToString(Global.sensitivity);

	}

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouse)
		{
			cam.Position = new Vector2(cam.Position.X + mouse.Relative.X * camMoveSpeed, cam.Position.Y + mouse.Relative.Y * camMoveSpeed);
		}
    }

    public void OnReturn()
    {
        GetTree().ChangeSceneToFile("scenes/menu.tscn");
    }

    
    public void OnSliderValueChanged(float value)
    {
        Global.sensitivity = value;
        sensTextBox.Text = Convert.ToString(value);
    }

    public void OnSensTextChanged(String newText)
    {
        float newValue;
        if(float.TryParse(newText, out newValue))
        {
            if(newValue > 10)
            {
                Global.sensitivity = 10.0f;
                slider.Value = 10.0;
                sensTextBox.Text = Convert.ToString("10");
                return;
            }
            else if(newValue < 0)
            {
                Global.sensitivity = 0;
                slider.Value = 0;
                sensTextBox.Text = Convert.ToString("0");
                return;
            }
            else
            {
                Global.sensitivity = newValue;
                slider.Value = newValue;
                sensTextBox.Text = Convert.ToString(newValue);
                GD.Print(newValue);
            }
        }
        else
        {
            return;
        }
    }


}
