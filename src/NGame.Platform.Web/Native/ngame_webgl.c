#include <emscripten/html5.h>
#include <GLES3/gl3.h>
#include <stddef.h>
#include <stdint.h>

typedef struct {
    float transform[16];
    float uv_rect[4];
    float color[4];
    float pivot[2];
    unsigned int texture;
    int scissor_x;
    int scissor_y;
    int scissor_width;
    int scissor_height;
    int has_scissor;
} NgWebSprite;

typedef struct {
    float position[2];
    float uv[2];
} NgWebTile;

typedef struct {
    unsigned int texture;
    float transform[16];
    float uv_size[2];
    float half_texel[2];
    int tile_offset;
    int tile_count;
    int scissor_x;
    int scissor_y;
    int scissor_width;
    int scissor_height;
    int has_scissor;
} NgWebTileMap;

typedef struct {
    float position[3];
    float color[4];
    float texture_coordinate[2];
} NgWebVertex;

typedef struct {
    unsigned int texture;
    float transform[16];
    float projection[16];
    int index_start;
    int index_count;
    int scissor_x;
    int scissor_y;
    int scissor_width;
    int scissor_height;
    int has_scissor;
} NgWebTriangleBatch;

static EMSCRIPTEN_WEBGL_CONTEXT_HANDLE context = 0;
static int viewport_width = 0;
static int viewport_height = 0;

static GLuint sprite_program = 0;
static GLuint tile_program = 0;
static GLuint triangle_program = 0;

static GLuint sprite_vao = 0;
static GLuint sprite_vbo = 0;
static GLuint tile_vao = 0;
static GLuint tile_vbo = 0;
static GLuint triangle_vao = 0;
static GLuint triangle_vbo = 0;
static GLuint triangle_ibo = 0;
static GLuint global_buffer = 0;
static GLuint white_texture = 0;

static GLint sprite_texture_location = -1;
static GLint tile_texture_location = -1;
static GLint tile_map_transform_location = -1;
static GLint tile_uv_size_location = -1;
static GLint tile_half_texel_location = -1;
static GLint triangle_texture_location = -1;
static GLint triangle_projection_location = -1;
static GLint triangle_transform_location = -1;

static const char* sprite_vertex_shader =
    "#version 300 es\n"
    "precision highp float;\n"
    "layout(std140) uniform GlobalBuffer { mat4 cameraTransform; } globalBuffer;\n"
    "layout(location = 0) in vec4 aTransformRow0;\n"
    "layout(location = 1) in vec4 aTransformRow1;\n"
    "layout(location = 2) in vec4 aTransformRow2;\n"
    "layout(location = 3) in vec4 aTransformRow3;\n"
    "layout(location = 4) in vec4 aUvRect;\n"
    "layout(location = 5) in vec4 aColor;\n"
    "layout(location = 6) in vec2 aPivot;\n"
    "flat out vec4 vertColor;\n"
    "out highp vec2 fragTexCoords;\n"
    "void main()\n"
    "{\n"
    "    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));\n"
    "    vertColor = aColor;\n"
    "    fragTexCoords = aUvRect.xy + vec2(corner.x, 1.0 - corner.y) * aUvRect.zw;\n"
    "    mat4 spriteTransform = mat4(aTransformRow0, aTransformRow1, aTransformRow2, aTransformRow3);\n"
    "    vec4 local = vec4(corner - aPivot, 0.0, 1.0);\n"
    "    vec4 world = spriteTransform * local;\n"
    "    gl_Position = globalBuffer.cameraTransform * world;\n"
    "}\n";

static const char* sprite_fragment_shader =
    "#version 300 es\n"
    "precision mediump float;\n"
    "uniform sampler2D uTexture;\n"
    "flat in vec4 vertColor;\n"
    "in highp vec2 fragTexCoords;\n"
    "out vec4 outColor;\n"
    "void main()\n"
    "{\n"
    "    outColor = texture(uTexture, fragTexCoords) * vertColor;\n"
    "}\n";

static const char* tile_vertex_shader =
    "#version 300 es\n"
    "precision highp float;\n"
    "layout(std140) uniform GlobalBuffer { mat4 cameraTransform; } globalBuffer;\n"
    "uniform mat4 uMapTransform;\n"
    "uniform vec2 uUvSize;\n"
    "uniform vec2 uHalfTexel;\n"
    "layout(location = 0) in vec2 aPosition;\n"
    "layout(location = 1) in vec2 aUv;\n"
    "out highp vec2 fragTexCoords;\n"
    "void main()\n"
    "{\n"
    "    vec2 corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));\n"
    "    vec2 uvCorner = vec2(corner.x, 1.0 - corner.y);\n"
    "    fragTexCoords = aUv + uHalfTexel + uvCorner * (uUvSize - 2.0 * uHalfTexel);\n"
    "    gl_Position = globalBuffer.cameraTransform * uMapTransform * vec4(aPosition + corner, 0.0, 1.0);\n"
    "}\n";

static const char* tile_fragment_shader =
    "#version 300 es\n"
    "precision mediump float;\n"
    "uniform sampler2D uTexture;\n"
    "in highp vec2 fragTexCoords;\n"
    "out vec4 outColor;\n"
    "void main()\n"
    "{\n"
    "    outColor = texture(uTexture, fragTexCoords);\n"
    "}\n";

static const char* triangle_vertex_shader =
    "#version 300 es\n"
    "precision highp float;\n"
    "layout(location = 0) in vec3 aPosition;\n"
    "layout(location = 1) in vec4 aColor;\n"
    "layout(location = 2) in vec2 aTexCoord;\n"
    "uniform mat4 uProjection;\n"
    "uniform mat4 uTransform;\n"
    "out vec4 vertColor;\n"
    "out vec2 vertTexCoord;\n"
    "void main()\n"
    "{\n"
    "    gl_Position = uProjection * uTransform * vec4(aPosition, 1.0);\n"
    "    vertColor = aColor;\n"
    "    vertTexCoord = aTexCoord;\n"
    "}\n";

static const char* triangle_fragment_shader =
    "#version 300 es\n"
    "precision mediump float;\n"
    "in vec4 vertColor;\n"
    "in vec2 vertTexCoord;\n"
    "out vec4 outColor;\n"
    "uniform sampler2D uTexture;\n"
    "void main()\n"
    "{\n"
    "    outColor = texture(uTexture, vertTexCoord) * vertColor;\n"
    "}\n";

static GLuint compile_shader(GLenum type, const char* source) {
    GLuint shader = glCreateShader(type);
    glShaderSource(shader, 1, &source, NULL);
    glCompileShader(shader);
    return shader;
}

static GLuint link_program(const char* vertex_source, const char* fragment_source) {
    GLuint vertex_shader = compile_shader(GL_VERTEX_SHADER, vertex_source);
    GLuint fragment_shader = compile_shader(GL_FRAGMENT_SHADER, fragment_source);
    GLuint program = glCreateProgram();
    glAttachShader(program, vertex_shader);
    glAttachShader(program, fragment_shader);
    glLinkProgram(program);
    glDetachShader(program, vertex_shader);
    glDetachShader(program, fragment_shader);
    glDeleteShader(vertex_shader);
    glDeleteShader(fragment_shader);
    return program;
}

static void bind_global_block(GLuint program) {
    GLuint block_index = glGetUniformBlockIndex(program, "GlobalBuffer");
    glUniformBlockBinding(program, block_index, 0);
}

static void setup_sprite_attributes(void) {
    const GLsizei stride = (GLsizei)sizeof(NgWebSprite);
    for (int row = 0; row < 4; row++) {
        glEnableVertexAttribArray((GLuint)row);
        glVertexAttribPointer(
            (GLuint)row,
            4,
            GL_FLOAT,
            GL_FALSE,
            stride,
            (const void*)(uintptr_t)(row * 4 * sizeof(float))
        );
        glVertexAttribDivisor((GLuint)row, 1);
    }

    glEnableVertexAttribArray(4);
    glVertexAttribPointer(
        4,
        4,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebSprite, uv_rect)
    );
    glVertexAttribDivisor(4, 1);

    glEnableVertexAttribArray(5);
    glVertexAttribPointer(
        5,
        4,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebSprite, color)
    );
    glVertexAttribDivisor(5, 1);

    glEnableVertexAttribArray(6);
    glVertexAttribPointer(
        6,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebSprite, pivot)
    );
    glVertexAttribDivisor(6, 1);
}

static void bind_sprite_instance_attributes(int start_index) {
    const GLsizei stride = (GLsizei)sizeof(NgWebSprite);
    const uintptr_t base = (uintptr_t)start_index * sizeof(NgWebSprite);
    glBindBuffer(GL_ARRAY_BUFFER, sprite_vbo);
    for (int row = 0; row < 4; row++) {
        glVertexAttribPointer(
            (GLuint)row,
            4,
            GL_FLOAT,
            GL_FALSE,
            stride,
            (const void*)(base + (uintptr_t)row * 4 * sizeof(float))
        );
    }
    glVertexAttribPointer(
        4,
        4,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)(base + offsetof(NgWebSprite, uv_rect))
    );
    glVertexAttribPointer(
        5,
        4,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)(base + offsetof(NgWebSprite, color))
    );
    glVertexAttribPointer(
        6,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)(base + offsetof(NgWebSprite, pivot))
    );
}

static void setup_tile_attributes(void) {
    const GLsizei stride = (GLsizei)sizeof(NgWebTile);
    glEnableVertexAttribArray(0);
    glVertexAttribPointer(0, 2, GL_FLOAT, GL_FALSE, stride, (const void*)0);
    glVertexAttribDivisor(0, 1);

    glEnableVertexAttribArray(1);
    glVertexAttribPointer(
        1,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebTile, uv)
    );
    glVertexAttribDivisor(1, 1);
}

static void bind_tile_instance_attributes(int start_index) {
    const GLsizei stride = (GLsizei)sizeof(NgWebTile);
    const uintptr_t base = (uintptr_t)start_index * sizeof(NgWebTile);
    glBindBuffer(GL_ARRAY_BUFFER, tile_vbo);
    glVertexAttribPointer(
        0,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)base
    );
    glVertexAttribPointer(
        1,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)(base + offsetof(NgWebTile, uv))
    );
}

static void setup_triangle_attributes(void) {
    const GLsizei stride = (GLsizei)sizeof(NgWebVertex);
    glEnableVertexAttribArray(0);
    glVertexAttribPointer(0, 3, GL_FLOAT, GL_FALSE, stride, (const void*)0);
    glVertexAttribDivisor(0, 0);

    glEnableVertexAttribArray(1);
    glVertexAttribPointer(
        1,
        4,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebVertex, color)
    );
    glVertexAttribDivisor(1, 0);

    glEnableVertexAttribArray(2);
    glVertexAttribPointer(
        2,
        2,
        GL_FLOAT,
        GL_FALSE,
        stride,
        (const void*)offsetof(NgWebVertex, texture_coordinate)
    );
    glVertexAttribDivisor(2, 0);
}

static void apply_scissor(
    int has_scissor,
    int x,
    int y,
    int width,
    int height
) {
    if (!has_scissor) {
        glDisable(GL_SCISSOR_TEST);
        return;
    }

    glEnable(GL_SCISSOR_TEST);
    glScissor(
        x,
        viewport_height - (y + height),
        width > 0 ? width : 0,
        height > 0 ? height : 0
    );
}

int ng_webgl_init(const char* canvas_selector) {
    EmscriptenWebGLContextAttributes attributes;
    emscripten_webgl_init_context_attributes(&attributes);
    attributes.majorVersion = 2;
    attributes.minorVersion = 0;

    context = emscripten_webgl_create_context(canvas_selector, &attributes);
    if (context <= 0) return 0;

    if (emscripten_webgl_make_context_current(context) != EMSCRIPTEN_RESULT_SUCCESS) {
        emscripten_webgl_destroy_context(context);
        context = 0;
        return 0;
    }

    sprite_program = link_program(sprite_vertex_shader, sprite_fragment_shader);
    tile_program = link_program(tile_vertex_shader, tile_fragment_shader);
    triangle_program = link_program(triangle_vertex_shader, triangle_fragment_shader);

    bind_global_block(sprite_program);
    bind_global_block(tile_program);

    sprite_texture_location = glGetUniformLocation(sprite_program, "uTexture");
    tile_texture_location = glGetUniformLocation(tile_program, "uTexture");
    tile_map_transform_location = glGetUniformLocation(tile_program, "uMapTransform");
    tile_uv_size_location = glGetUniformLocation(tile_program, "uUvSize");
    tile_half_texel_location = glGetUniformLocation(tile_program, "uHalfTexel");
    triangle_texture_location = glGetUniformLocation(triangle_program, "uTexture");
    triangle_projection_location = glGetUniformLocation(triangle_program, "uProjection");
    triangle_transform_location = glGetUniformLocation(triangle_program, "uTransform");

    glUseProgram(sprite_program);
    glUniform1i(sprite_texture_location, 0);

    glUseProgram(tile_program);
    glUniform1i(tile_texture_location, 0);

    glUseProgram(triangle_program);
    glUniform1i(triangle_texture_location, 0);

    glGenVertexArrays(1, &sprite_vao);
    glBindVertexArray(sprite_vao);
    glGenBuffers(1, &sprite_vbo);
    glBindBuffer(GL_ARRAY_BUFFER, sprite_vbo);
    glBufferData(GL_ARRAY_BUFFER, 0, NULL, GL_DYNAMIC_DRAW);
    setup_sprite_attributes();

    glGenVertexArrays(1, &tile_vao);
    glBindVertexArray(tile_vao);
    glGenBuffers(1, &tile_vbo);
    glBindBuffer(GL_ARRAY_BUFFER, tile_vbo);
    glBufferData(GL_ARRAY_BUFFER, 0, NULL, GL_DYNAMIC_DRAW);
    setup_tile_attributes();

    glGenVertexArrays(1, &triangle_vao);
    glBindVertexArray(triangle_vao);
    glGenBuffers(1, &triangle_vbo);
    glBindBuffer(GL_ARRAY_BUFFER, triangle_vbo);
    glBufferData(GL_ARRAY_BUFFER, 0, NULL, GL_DYNAMIC_DRAW);
    glGenBuffers(1, &triangle_ibo);
    glBindBuffer(GL_ELEMENT_ARRAY_BUFFER, triangle_ibo);
    glBufferData(GL_ELEMENT_ARRAY_BUFFER, 0, NULL, GL_DYNAMIC_DRAW);
    setup_triangle_attributes();

    glGenBuffers(1, &global_buffer);
    glBindBuffer(GL_UNIFORM_BUFFER, global_buffer);
    glBufferData(GL_UNIFORM_BUFFER, 64, NULL, GL_DYNAMIC_DRAW);
    glBindBufferBase(GL_UNIFORM_BUFFER, 0, global_buffer);

    glGenTextures(1, &white_texture);
    glActiveTexture(GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_2D, white_texture);
    unsigned char white[4] = { 255, 255, 255, 255 };
    glTexImage2D(
        GL_TEXTURE_2D,
        0,
        GL_RGBA8,
        1,
        1,
        0,
        GL_RGBA,
        GL_UNSIGNED_BYTE,
        white
    );
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, GL_CLAMP_TO_EDGE);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, GL_CLAMP_TO_EDGE);

    glBindVertexArray(0);
    glUseProgram(0);

    return 1;
}

void ng_webgl_shutdown(void) {
    if (context <= 0) return;

    if (white_texture) glDeleteTextures(1, &white_texture);
    if (global_buffer) glDeleteBuffers(1, &global_buffer);
    if (sprite_vao) glDeleteVertexArrays(1, &sprite_vao);
    if (sprite_vbo) glDeleteBuffers(1, &sprite_vbo);
    if (tile_vao) glDeleteVertexArrays(1, &tile_vao);
    if (tile_vbo) glDeleteBuffers(1, &tile_vbo);
    if (triangle_vao) glDeleteVertexArrays(1, &triangle_vao);
    if (triangle_vbo) glDeleteBuffers(1, &triangle_vbo);
    if (triangle_ibo) glDeleteBuffers(1, &triangle_ibo);
    if (sprite_program) glDeleteProgram(sprite_program);
    if (tile_program) glDeleteProgram(tile_program);
    if (triangle_program) glDeleteProgram(triangle_program);

    emscripten_webgl_destroy_context(context);

    context = 0;
    white_texture = 0;
    global_buffer = 0;
    sprite_vao = sprite_vbo = tile_vao = tile_vbo = 0;
    triangle_vao = triangle_vbo = triangle_ibo = 0;
    sprite_program = tile_program = triangle_program = 0;
    viewport_width = viewport_height = 0;
}

void ng_webgl_begin_frame(
    int width,
    int height,
    const float* camera_view_projection,
    float red,
    float green,
    float blue,
    float alpha
) {
    viewport_width = width;
    viewport_height = height;

    glBindFramebuffer(GL_FRAMEBUFFER, 0);
    glViewport(0, 0, width, height);
    glDisable(GL_DEPTH_TEST);
    glDisable(GL_CULL_FACE);
    glEnable(GL_BLEND);
    glBlendFunc(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA);
    glDisable(GL_SCISSOR_TEST);
    glClearColor(red, green, blue, alpha);
    glClear(GL_COLOR_BUFFER_BIT);

    glBindBuffer(GL_UNIFORM_BUFFER, global_buffer);
    glBufferSubData(GL_UNIFORM_BUFFER, 0, 64, camera_view_projection);
    glBindBufferBase(GL_UNIFORM_BUFFER, 0, global_buffer);
}

void ng_webgl_end_frame(void) {
    glDisable(GL_SCISSOR_TEST);
}

unsigned int ng_webgl_create_texture(
    int width,
    int height,
    const unsigned char* rgba,
    int min_filter,
    int mag_filter,
    int wrap_u,
    int wrap_v,
    int generate_mipmaps
) {
    GLuint handle = 0;
    glGenTextures(1, &handle);
    glActiveTexture(GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_2D, handle);
    glTexImage2D(
        GL_TEXTURE_2D,
        0,
        GL_RGBA8,
        width,
        height,
        0,
        GL_RGBA,
        GL_UNSIGNED_BYTE,
        rgba
    );
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, min_filter);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, mag_filter);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, wrap_u);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, wrap_v);
    if (generate_mipmaps) glGenerateMipmap(GL_TEXTURE_2D);
    return handle;
}

void ng_webgl_update_texture(
    unsigned int handle,
    int x,
    int y,
    int width,
    int height,
    const unsigned char* rgba
) {
    glActiveTexture(GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_2D, handle);
    glTexSubImage2D(
        GL_TEXTURE_2D,
        0,
        x,
        y,
        width,
        height,
        GL_RGBA,
        GL_UNSIGNED_BYTE,
        rgba
    );
}

void ng_webgl_delete_texture(unsigned int handle) {
    GLuint textures[1] = { handle };
    glDeleteTextures(1, textures);
}

void ng_webgl_draw_sprites(const NgWebSprite* sprites, int count) {
    if (count <= 0) return;

    glUseProgram(sprite_program);
    glBindVertexArray(sprite_vao);
    glBindBuffer(GL_ARRAY_BUFFER, sprite_vbo);
    glBufferData(
        GL_ARRAY_BUFFER,
        (GLsizeiptr)((size_t)count * sizeof(NgWebSprite)),
        sprites,
        GL_DYNAMIC_DRAW
    );
    glActiveTexture(GL_TEXTURE0);

    int slot = 0;
    while (slot < count) {
        const NgWebSprite* first = &sprites[slot];
        int end = slot + 1;
        while (
            end < count &&
            sprites[end].texture == first->texture &&
            sprites[end].has_scissor == first->has_scissor &&
            (!first->has_scissor ||
             (sprites[end].scissor_x == first->scissor_x &&
              sprites[end].scissor_y == first->scissor_y &&
              sprites[end].scissor_width == first->scissor_width &&
              sprites[end].scissor_height == first->scissor_height))
        ) {
            end++;
        }

        apply_scissor(
            first->has_scissor,
            first->scissor_x,
            first->scissor_y,
            first->scissor_width,
            first->scissor_height
        );
        bind_sprite_instance_attributes(slot);
        glBindTexture(GL_TEXTURE_2D, first->texture);
        glDrawArraysInstanced(GL_TRIANGLE_STRIP, 0, 4, end - slot);
        slot = end;
    }
}

void ng_webgl_draw_tilemaps(
    const NgWebTileMap* maps,
    int map_count,
    const NgWebTile* tiles,
    int tile_count
) {
    if (map_count <= 0 || tile_count <= 0) return;

    glUseProgram(tile_program);
    glBindVertexArray(tile_vao);
    glBindBuffer(GL_ARRAY_BUFFER, tile_vbo);
    glBufferData(
        GL_ARRAY_BUFFER,
        (GLsizeiptr)((size_t)tile_count * sizeof(NgWebTile)),
        tiles,
        GL_DYNAMIC_DRAW
    );
    glActiveTexture(GL_TEXTURE0);

    for (int index = 0; index < map_count; index++) {
        const NgWebTileMap* map = &maps[index];
        if (map->tile_count <= 0) continue;

        glBindTexture(GL_TEXTURE_2D, map->texture);
        glUniformMatrix4fv(tile_map_transform_location, 1, GL_FALSE, map->transform);
        glUniform2f(tile_uv_size_location, map->uv_size[0], map->uv_size[1]);
        glUniform2f(tile_half_texel_location, map->half_texel[0], map->half_texel[1]);
        bind_tile_instance_attributes(map->tile_offset);
        apply_scissor(
            map->has_scissor,
            map->scissor_x,
            map->scissor_y,
            map->scissor_width,
            map->scissor_height
        );
        glDrawArraysInstanced(GL_TRIANGLE_STRIP, 0, 4, map->tile_count);
    }
}

void ng_webgl_draw_triangles(
    const NgWebTriangleBatch* batches,
    int batch_count,
    const NgWebVertex* vertices,
    int vertex_count,
    const unsigned int* indices,
    int index_count
) {
    if (batch_count <= 0 || vertex_count <= 0 || index_count <= 0) return;

    glUseProgram(triangle_program);
    glBindVertexArray(triangle_vao);
    glBindBuffer(GL_ARRAY_BUFFER, triangle_vbo);
    glBufferData(
        GL_ARRAY_BUFFER,
        (GLsizeiptr)((size_t)vertex_count * sizeof(NgWebVertex)),
        vertices,
        GL_DYNAMIC_DRAW
    );
    glBindBuffer(GL_ELEMENT_ARRAY_BUFFER, triangle_ibo);
    glBufferData(
        GL_ELEMENT_ARRAY_BUFFER,
        (GLsizeiptr)((size_t)index_count * sizeof(unsigned int)),
        indices,
        GL_DYNAMIC_DRAW
    );
    glActiveTexture(GL_TEXTURE0);

    for (int index = 0; index < batch_count; index++) {
        const NgWebTriangleBatch* batch = &batches[index];
        if (batch->index_count <= 0) continue;

        glUniformMatrix4fv(triangle_projection_location, 1, GL_FALSE, batch->projection);
        glUniformMatrix4fv(triangle_transform_location, 1, GL_FALSE, batch->transform);
        glBindTexture(
            GL_TEXTURE_2D,
            batch->texture != 0 ? batch->texture : white_texture
        );
        apply_scissor(
            batch->has_scissor,
            batch->scissor_x,
            batch->scissor_y,
            batch->scissor_width,
            batch->scissor_height
        );
        glDrawElements(
            GL_TRIANGLES,
            batch->index_count,
            GL_UNSIGNED_INT,
            (const void*)((uintptr_t)batch->index_start * sizeof(unsigned int))
        );
    }
}
