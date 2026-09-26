#version 310 es

in vec3 aPosition;


layout (binding = 0) readonly buffer GlobalBuffer {
    mat4 cameraTransform;
} globalBuffer;

struct ObjectData {
    mat4 model;
    vec4 color;
    vec4 spriteRectangle;
    vec4 textureIdAndOffset;
};
layout (binding = 1) readonly buffer ObjectBuffer {
    ObjectData objects[];
} objectBuffer;

uniform int startIndex;

out vec4 color;
out vec2 frag_texCoords;

void main()
{
    ObjectData objectData = objectBuffer.objects[startIndex + gl_InstanceID];
    color = objectData.color;
    vec2 offset = objectData.textureIdAndOffset.xy;

    float relativeFragCoordX = aPosition.x * objectData.spriteRectangle.z;
    float relativeFragCoordY = (1.0 - aPosition.y) * objectData.spriteRectangle.w;
    vec2 relativeFragCoord = vec2(relativeFragCoordX, relativeFragCoordY);
    frag_texCoords = objectData.spriteRectangle.xy + relativeFragCoord;

    gl_Position = globalBuffer.cameraTransform * objectData.model *
    vec4(aPosition.xy - offset, aPosition.z, 1.0);
}
