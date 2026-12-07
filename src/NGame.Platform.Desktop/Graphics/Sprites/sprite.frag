#version 310 es
precision mediump float;

uniform sampler2D uTexture;

flat in vec4 color;
in highp vec2 frag_texCoords;

out vec4 out_color;

void main()
{
    vec4 texColor = texture(uTexture, frag_texCoords);
    out_color = texColor * color;
}
