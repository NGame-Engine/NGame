#version 310 es

layout (std140, binding = 0) uniform GlobalBuffer {
    mat4 cameraTransform;
};

layout (std140, binding = 1) uniform SpriteMap {
    mat4 mapPosition;
    vec2 uvSize;
    vec2 halfTexel;
};

layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec2 aUv;


out vec2 frag_texCoords;

void main()
{
    // Triangle strip corners: (0,0) (1,0) (0,1) (1,1)
    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));

    vec2 uvCorner = vec2(corner.x, 1.0 - corner.y);
    frag_texCoords = aUv + halfTexel + uvCorner * (uvSize - 2.0 * halfTexel);

    gl_Position = cameraTransform * mapPosition * vec4(aPosition + corner, 0, 1.0);
}
