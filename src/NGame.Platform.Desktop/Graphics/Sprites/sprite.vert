#version 310 es

layout (std140, binding = 0) uniform GlobalBuffer {
    mat4 cameraTransform;
} globalBuffer;

layout (std140, binding = 1) uniform SpriteRectangle {
    vec4 spriteRectangles[1024];
};

layout(location = 0) in vec4 aColor;
layout(location = 1) in vec4 aTransformRow0;
layout(location = 2) in vec4 aTransformRow1;
layout(location = 3) in vec4 aTransformRow2;
layout(location = 4) in vec4 aTransformRow3;
layout(location = 5) in ivec4 aSpriteRectangleIndex;
layout(location = 6) in vec2 aOffset;

flat out vec4 color;
out vec2 frag_texCoords;

void main()
{
    // Triangle strip corners: (0,0) (1,0) (0,1) (1,1)
    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));

    color = aColor;
    vec2 offset = aOffset;

    vec4 aSpriteRectangle = spriteRectangles[aSpriteRectangleIndex.x];
    frag_texCoords = aSpriteRectangle.xy + vec2(corner.x, 1.0 - corner.y) * aSpriteRectangle.zw;

    mat4 spriteTransform = mat4(aTransformRow0, aTransformRow1, aTransformRow2, aTransformRow3);
    vec4 local = vec4(corner - offset, 0.0, 1.0);
    vec4 world = spriteTransform * local;
    gl_Position = globalBuffer.cameraTransform * world;
}
