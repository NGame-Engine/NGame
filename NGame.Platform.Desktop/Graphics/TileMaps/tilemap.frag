#version 310 es
precision mediump float;

uniform sampler2D uTexture;

in highp vec2 frag_texCoords;

out vec4 out_color;

void main()
{
    out_color = texture(uTexture, frag_texCoords);
}
