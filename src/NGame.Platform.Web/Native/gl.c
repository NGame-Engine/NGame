#include <emscripten/html5.h>
#include <GLES3/gl3.h>

int gl_init(void) {
    EmscriptenWebGLContextAttributes a;
    emscripten_webgl_init_context_attributes(&a);
    a.majorVersion = 2;
    EMSCRIPTEN_WEBGL_CONTEXT_HANDLE ctx =
        emscripten_webgl_create_context("#canvas", &a);
    if (ctx <= 0) return 0;
    emscripten_webgl_make_context_current(ctx);
    return 1;
}

void gl_clear(float r, float g, float b, float a) {
    glClearColor(r, g, b, a);
    glClear(GL_COLOR_BUFFER_BIT);
}

unsigned gl_create_buffer(const float* data, int byteSize) {
    GLuint buf;
    glGenBuffers(1, &buf);
    glBindBuffer(GL_ARRAY_BUFFER, buf);
    glBufferData(GL_ARRAY_BUFFER, byteSize, data, GL_DYNAMIC_DRAW);
    return buf;
}

void gl_draw_instanced(int count, int instances) {
    glDrawElementsInstanced(GL_TRIANGLES, count, GL_UNSIGNED_SHORT, 0, instances);
}
