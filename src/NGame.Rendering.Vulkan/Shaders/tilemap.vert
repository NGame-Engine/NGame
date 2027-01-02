#version 450

layout(set = 0, binding = 0, std140) uniform GlobalBuffer
{
    mat4 cameraTransform;
} globalBuffer;

struct GpuTile
{
    vec2 Position;
    vec2 Uv;
};

layout(set = 0, binding = 1, std430) readonly buffer TileBuffer
{
    GpuTile tiles[];
} tileBuffer;

layout(push_constant) uniform TilePushConstants
{
    mat4 mapTransform;
    vec2 uvSize;
    vec2 halfTexel;
    uint baseInstance;
} pc;

layout(location = 0) out vec2 fragTexCoords;

void main()
{
    vec2 corner = vec2(float(gl_VertexIndex & 1), float(gl_VertexIndex >> 1));
    GpuTile tile = tileBuffer.tiles[pc.baseInstance + uint(gl_InstanceIndex)];

    vec2 uvCorner = vec2(corner.x, 1.0 - corner.y);
    fragTexCoords = tile.Uv + pc.halfTexel + uvCorner * (pc.uvSize - 2.0 * pc.halfTexel);

    gl_Position = globalBuffer.cameraTransform * pc.mapTransform * vec4(tile.Position + corner, 0.0, 1.0);
    gl_Position.y = -gl_Position.y;
}
