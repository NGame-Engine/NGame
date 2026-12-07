#version 310 es

layout (std140, binding = 0) uniform GlobalBuffer {
    mat4 cameraTransform;
} globalBuffer;

layout (std140, binding = 1) uniform SpriteRectangle {
    vec4 spriteRectangles[1024];
};

layout(location = 0) in vec4 aColor;
layout(location = 1) in vec4 aMatrixPart1;
layout(location = 2) in vec4 aPositionAndOffset;
layout(location = 3) in ivec4 aSpriteRectangleIndex;


flat out vec4 color;
out vec2 frag_texCoords;

void main()
{
    // Triangle strip corners: (0,0) (1,0) (0,1) (1,1)
    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));

    color = aColor;
    vec2 offset = aPositionAndOffset.zw;

    vec4 aSpriteRectangle = spriteRectangles[aSpriteRectangleIndex.x];
    frag_texCoords = aSpriteRectangle.xy + vec2(corner.x, 1.0 - corner.y) * aSpriteRectangle.zw;

    vec2 position = mat2(aMatrixPart1) * (corner.xy - offset) + aPositionAndOffset.xy;
    gl_Position = globalBuffer.cameraTransform * vec4(position, 0, 1.0);
}
