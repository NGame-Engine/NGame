layout (std140) uniform GlobalBuffer {
    mat4 cameraTransform;
} globalBuffer;

uniform mat4 uMapTransform;
uniform vec2 uUvSize;
uniform vec2 uHalfTexel;

layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec2 aUv;

out NGAME_HIGHP vec2 fragTexCoords;

void main()
{
    // Triangle strip corners: (0,0) (1,0) (0,1) (1,1)
    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));

    vec2 uvCorner = vec2(corner.x, 1.0 - corner.y);
    fragTexCoords =
        aUv + uHalfTexel + uvCorner * (uUvSize - 2.0 * uHalfTexel);

    gl_Position =
        globalBuffer.cameraTransform * uMapTransform * vec4(aPosition + corner, 0, 1.0);
}
