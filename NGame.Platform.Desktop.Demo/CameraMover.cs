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
		if (Input.IsDown(InputSlotId.KeyA))
		{
			_transform.Position -= Vector3.UnitX * 0.1f;
		}

		if (Input.IsDown(InputSlotId.KeyD))
		{
			_transform.Position += Vector3.UnitX * 0.1f;
		}

		if (Input.IsDown(InputSlotId.KeyW))
		{
			_transform.Position += Vector3.UnitY * 0.1f;
		}

		if (Input.IsDown(InputSlotId.KeyS))
		{
			_transform.Position -= Vector3.UnitY * 0.1f;
		}

		if (Input.IsDown(InputSlotId.KeyQ))
		{
			_transform.EulerAngles -= Vector3.UnitY * 5f;
		}

		if (Input.IsDown(InputSlotId.KeyE))
		{
			_transform.EulerAngles += Vector3.UnitY * 5f;
		}
	}
}
