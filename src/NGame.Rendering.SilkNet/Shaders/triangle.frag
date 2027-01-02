in vec4 vertColor;
in vec2 vertTexCoord;

out vec4 outColor;

uniform sampler2D uTexture;

void main()
{
    outColor = texture(uTexture, vertTexCoord) * vertColor;
}
