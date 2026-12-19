using System.Numerics;
using NGame.Engine;

namespace NGame.Platform.Desktop.Demo;



[Component(Discriminator = "CameraMover")]
public class CameraMover : Script
{
	private IComponentWrapper<Transform> _transform = null!;


	public override void OnEnable()
	{
		_transform = Components.GetWrapped<Transform>();
	}


	public override void OnUpdate()
	{
		if (Input.IsDown(InputId.KeyA))
		{
			_transform.Position -= Vector3.UnitX * 0.1f;
		}

		if (Input.IsDown(InputId.KeyD))
		{
			_transform.Position += Vector3.UnitX * 0.1f;
		}

		if (Input.IsDown(InputId.KeyW))
		{
			_transform.Position += Vector3.UnitY * 0.1f;
		}

		if (Input.IsDown(InputId.KeyS))
		{
			_transform.Position -= Vector3.UnitY * 0.1f;
		}

		if (Input.IsDown(InputId.KeyQ))
		{
			_transform.EulerAngles -= Vector3.UnitY * 5f;
		}

		if (Input.IsDown(InputId.KeyE))
		{
			_transform.EulerAngles += Vector3.UnitY * 5f;
		}
	}
}
