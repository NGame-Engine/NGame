using System.Numerics;
using System.Runtime.InteropServices;
using ImGuiNET;
using NGame.Ecs;
using NGame.Engine;
using NGame.Rendering;
using ImGuiApi = ImGuiNET.ImGui;

namespace NGame.Plugin.ImGui.NET;



internal sealed class ImGuiRendererSystem : IComponentChangeListener<ImGuiRenderer>, IRenderPass, IDisposable
{
	private readonly IEcs _ecs;
	private readonly IInput _input;
	private readonly ITextureFactory _textureFactory;
	private readonly ImGuiUI _ui;
	private readonly ImGuiInputAdapter _inputAdapter;
	private readonly Dictionary<Guid, RenderSpace> _instances = [];
	private readonly Dictionary<IntPtr, ITexture2D> _textures = [];
	private readonly System.Diagnostics.Stopwatch _stopwatch = System.Diagnostics.Stopwatch.StartNew();
	private readonly IntPtr _context;
	private readonly IntPtr _fontTextureId;
	private readonly ITexture2D _fontTexture;
	private double _lastTime;
	private bool _disposed;


	public ImGuiRendererSystem(
			IEcs ecs,
			IInput input,
			ITextureFactory textureFactory,
			ImGuiUI ui
	)
	{
		_ecs = ecs;
		_input = input;
		_textureFactory = textureFactory;
		_ui = ui;
		_inputAdapter = new ImGuiInputAdapter(input);

		_context = ImGuiApi.CreateContext();
		ImGuiApi.SetCurrentContext(_context);

		var io = ImGuiApi.GetIO();
		io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset;
		io.Fonts.AddFontDefault();
		io.Fonts.GetTexDataAsRGBA32(
				out IntPtr pixels,
				out var width,
				out var height
		);

		var textureData = new byte[width * height * 4];
		Marshal.Copy(pixels, textureData, 0, textureData.Length);
		_fontTexture = textureFactory.CreateTexture(
				width,
				height,
				TextureFormat.Rgba8,
				textureData,
				SamplerFilter.Linear,
				SamplerFilter.Linear,
				WrapMode.ClampToEdge,
				WrapMode.ClampToEdge,
				false
		);
		_fontTextureId = new IntPtr(1);
		_textures[_fontTextureId] = _fontTexture;
		io.Fonts.SetTexID(_fontTextureId);
		io.Fonts.ClearTexData();
	}


	public void Add(Guid entityId, ImGuiRenderer component) =>
			_instances[entityId] = component.Space;


	public void Remove(Guid entityId, ImGuiRenderer component) =>
			_instances.Remove(entityId);


	public void Collect(IRenderFrame frame)
	{
		if (_instances.Count == 0) return;

		var io = ImGuiApi.GetIO();
		io.DisplaySize = frame.ViewportSize;

		var now = _stopwatch.Elapsed.TotalSeconds;
		io.DeltaTime = (float)Math.Clamp(now - _lastTime, 1e-4, 0.1);
		_lastTime = now;

		_inputAdapter.Update(io);

		ImGuiApi.NewFrame();
		_ui.InvokeDraw();
		ImGuiApi.Render();
		_inputAdapter.UpdateCursor();

		foreach (var (entityId, space) in _instances)
		{
			var transformMatrix = _ecs.HasComponent<Transform>(entityId)
					? _ecs.GetOptionalComponent<Transform>(entityId).WorldMatrix
					: Matrix4x4.Identity;
			if (space == RenderSpace.World)
			{
				transformMatrix =
						Matrix4x4.CreateScale(1, -1, 1) * transformMatrix;
			}

			var layer = _ecs.GetOptionalComponent<RenderLayer>(entityId).Layer;
			var depth = space == RenderSpace.World
					? frame.GetDepth(transformMatrix.Translation)
					: 0f;

			SubmitDrawData(frame, layer, depth, space, transformMatrix);
		}
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_instances.Clear();
		_inputAdapter.Dispose();

		foreach (var texture in _textures.Values)
		{
			texture.Dispose();
		}

		_textures.Clear();

		if (_context != IntPtr.Zero)
		{
			ImGuiApi.DestroyContext(_context);
		}
	}


	private void SubmitDrawData(
			IRenderFrame frame,
			int layer,
			float depth,
			RenderSpace space,
			Matrix4x4 transform
	)
	{
		var drawData = ImGuiApi.GetDrawData();
		if (drawData.CmdListsCount == 0) return;

		var displayPos = drawData.DisplayPos;

		for (var listIndex = 0; listIndex < drawData.CmdListsCount; listIndex++)
		{
			var commandList = drawData.CmdLists[listIndex];
			var vertexCount = commandList.VtxBuffer.Size;
			if (vertexCount == 0) continue;

			var vertices = new RenderVertex[vertexCount];
			for (var vertexIndex = 0; vertexIndex < vertexCount; vertexIndex++)
			{
				var vertex = commandList.VtxBuffer[vertexIndex];
				vertices[vertexIndex] = new RenderVertex(
						new Vector3(vertex.pos - displayPos, 0f),
						ToColor(vertex.col),
						vertex.uv
				);
			}

			var commandBuffer = commandList.CmdBuffer;
			for (var commandIndex = 0; commandIndex < commandBuffer.Size; commandIndex++)
			{
				var command = commandBuffer[commandIndex];
				if (command.UserCallback != IntPtr.Zero) continue;
				if (command.ElemCount == 0) continue;

				var indices = new uint[command.ElemCount];
				for (var index = 0; index < indices.Length; index++)
				{
					var sourceIndex =
							commandList.IdxBuffer[
									(int)(command.IdxOffset + index)
							];
					indices[index] = (uint)sourceIndex + command.VtxOffset;
				}

				var clipRect = command.ClipRect;
				var left = (int)MathF.Floor(
						Math.Max(0f, clipRect.X - displayPos.X)
				);
				var top = (int)MathF.Floor(
						Math.Max(0f, clipRect.Y - displayPos.Y)
				);
				var right = (int)MathF.Ceiling(
						Math.Min(
								frame.ViewportSize.X,
								clipRect.Z - displayPos.X
						)
				);
				var bottom = (int)MathF.Ceiling(
						Math.Min(
								frame.ViewportSize.Y,
								clipRect.W - displayPos.Y
						)
				);

				frame.Draw(new TriangleDraw
				{
					Texture = ResolveTexture(command.TextureId),
					Vertices = vertices,
					Indices = indices,
					Space = space,
					Layer = layer,
					Depth = depth,
					Transform = transform,
					Scissor = new ScissorRect(
								left,
								top,
								Math.Max(0, right - left),
								Math.Max(0, bottom - top)
						),
				});
			}
		}
	}


	private ITexture2D? ResolveTexture(IntPtr textureId) =>
			_textures.GetValueOrDefault(textureId);


	private static Vector4 ToColor(uint packedColor)
	{
		var red = packedColor & 0xff;
		var green = (packedColor >> 8) & 0xff;
		var blue = (packedColor >> 16) & 0xff;
		var alpha = (packedColor >> 24) & 0xff;

		return new Vector4(
				red / 255f,
				green / 255f,
				blue / 255f,
				alpha / 255f
		);
	}
}
