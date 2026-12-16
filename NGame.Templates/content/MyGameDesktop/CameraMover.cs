using System.Numerics;
using NGame.Engine;

namespace MyGameDesktop;

public class CameraMover : Script
{
    private ComponentWrapper<Transform> _transform = null!;


    public override void OnEnable()
    {
        _transform = GetTransform();
    }


    public override void OnUpdate()
    {
        if (Input.IsDown(InputSlots.Key(KeyCode.A)))
        {
            _transform.Position -= Vector3.UnitX * 0.1f;
        }

        if (Input.IsDown(InputSlots.Key(KeyCode.D)))
        {
            _transform.Position += Vector3.UnitX * 0.1f;
        }

        if (Input.IsDown(InputSlots.Key(KeyCode.W)))
        {
            _transform.Position += Vector3.UnitY * 0.1f;
        }

        if (Input.IsDown(InputSlots.Key(KeyCode.S)))
        {
            _transform.Position -= Vector3.UnitY * 0.1f;
        }

        if (Input.IsDown(InputSlots.Key(KeyCode.Q)))
        {
            _transform.EulerAngles -= Vector3.UnitY * 5f;
        }

        if (Input.IsDown(InputSlots.Key(KeyCode.E)))
        {
            _transform.EulerAngles += Vector3.UnitY * 5f;
        }
    }
}