uniform sampler2D uTexture;

in NGAME_HIGHP vec2 fragTexCoords;

out vec4 outColor;

void main()
{
    outColor = texture(uTexture, fragTexCoords);
}
