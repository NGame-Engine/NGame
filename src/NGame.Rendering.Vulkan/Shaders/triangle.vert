#version 450

layout(location = 0) in vec3 inPosition;
layout(location = 1) in vec4 inColor;
layout(location = 2) in vec2 inTexCoord;

layout(push_constant) uniform TrianglePushConstants
{
    mat4 projection;
    mat4 transform;
} pc;

layout(location = 0) out vec4 vertColor;
layout(location = 1) out vec2 fragTexCoords;

void main()
{
    gl_Position = pc.projection * pc.transform * vec4(inPosition, 1.0);
    gl_Position.y = -gl_Position.y;
    vertColor = inColor;
    fragTexCoords = inTexCoord;
}
