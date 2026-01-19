#version 420

// Input vertex attributes
layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aTexCoords;

// Output to fragment shader
out vec3 FragPos;      // Fragment position in world space
out vec3 Normal;       // Normal vector in world space
out vec3 ViewDir;      // Direction from fragment to camera
out vec2 TexCoords;

// Uniforms
uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;
uniform vec3 viewPos;  // Camera position

void main()
{
    // Transform vertex position to world space
    FragPos = vec3(model * vec4(aPosition, 1.0));
    
    // Transform normal to world space (using normal matrix to handle non-uniform scaling)
    Normal = mat3(transpose(inverse(model))) * aNormal;
    
    // Calculate view direction (from fragment to camera)
    ViewDir = normalize(viewPos - FragPos);
    
    // Pass through texture coordinates
    TexCoords = aTexCoords;
    
    // Calculate final vertex position
    gl_Position = projection * view * model * vec4(aPosition, 1.0);
}
