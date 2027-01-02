uniform sampler2D uTexture;

flat in vec4 vertColor;
in NGAME_HIGHP vec2 fragTexCoords;

out vec4 outColor;

void main()
{
    outColor = texture(uTexture, fragTexCoords) * vertColor;
}
