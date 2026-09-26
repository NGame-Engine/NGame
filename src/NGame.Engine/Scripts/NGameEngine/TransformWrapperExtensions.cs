using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class TransformWrapperExtensions
{
	extension(ComponentWrapper<Transform> wrapper)
	{
		/// <summary>
		/// The translation relative to the parent transformation.
		/// </summary>
		public Vector3 Position
		{
			get => wrapper.Get().Position;
			set => wrapper.Edit((ref x) => x.Position = value);
		}

		/// <summary>
		/// The rotation relative to the parent transformation in Euler angles.
		/// </summary>
		public Vector3 EulerAngles
		{
			get => wrapper.Get().EulerAngles;
			set => wrapper.Edit((ref x) => x.EulerAngles = value);
		}

		/// <summary>
		/// The scaling relative to the parent transformation.
		/// </summary>
		public Vector3 Scale
		{
			get => wrapper.Get().Scale;
			set => wrapper.Edit((ref x) => x.Scale = value);
		}


		public Matrix4x4 Matrix
		{
			get => wrapper.Get().Matrix;
			set => wrapper.Edit((ref x) => x.Matrix = value);
		}
	}
}
