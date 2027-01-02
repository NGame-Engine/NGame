#version 450

layout(set = 0, binding = 0, std140) uniform GlobalBuffer
{
    mat4 cameraTransform;
} globalBuffer;

struct GpuSprite
{
    mat4 Transform;
    vec4 TextureRect;
    vec4 Color;
    vec2 Pivot;
};

layout(set = 0, binding = 1, std430) readonly buffer SpriteBuffer
{
    GpuSprite sprites[];
} spriteBuffer;

layout(push_constant) uniform SpritePushConstants
{
    uint baseInstance;
} pc;

layout(location = 0) out vec4 vertColor;
layout(location = 1) out vec2 fragTexCoords;

void main()
{
    vec2 corner = vec2(float(gl_VertexIndex & 1), float(gl_VertexIndex >> 1));
    GpuSprite sprite = spriteBuffer.sprites[pc.baseInstance + uint(gl_InstanceIndex)];

    vertColor = sprite.Color;
    fragTexCoords = sprite.TextureRect.xy + vec2(corner.x, 1.0 - corner.y) * sprite.TextureRect.zw;

    vec4 local = vec4(corner - sprite.Pivot, 0.0, 1.0);
    vec4 world = sprite.Transform * local;
    gl_Position = globalBuffer.cameraTransform * world;
    gl_Position.y = -gl_Position.y;
}
