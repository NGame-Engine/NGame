layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec4 aColor;
layout(location = 2) in vec2 aTexCoord;

uniform mat4 uProjection;
uniform mat4 uTransform;

out vec4 vertColor;
out vec2 vertTexCoord;

void main()
{
    gl_Position = uProjection * uTransform * vec4(aPosition, 1.0);
    vertColor = aColor;
    vertTexCoord = aTexCoord;
}
