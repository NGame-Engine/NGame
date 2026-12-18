using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class TransformWrapperExtensions
{
	extension(IComponentWrapper<Transform> wrapper)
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

		/// <summary>
		/// The ID of the parent entity. Null means this transform is a root.
		/// </summary>
		public Guid? ParentId
		{
			get => wrapper.Get().ParentId;
			set => wrapper.Edit((ref x) => x.ParentId = value);
		}

		/// <summary>
		/// The local transformation matrix, relative to the parent.
		/// </summary>
		public Matrix4x4 LocalMatrix => wrapper.Get().LocalMatrix;

		/// <summary>
		/// The world transformation matrix, computed by the transform hierarchy system.
		/// </summary>
		public Matrix4x4 WorldMatrix
		{
			get => wrapper.Get().WorldMatrix;
			set => wrapper.Edit((ref x) => x.WorldMatrix = value);
		}
	}
}
