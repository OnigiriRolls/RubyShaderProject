#version 420

// Input from vertex shader
in vec3 FragPos;       // Fragment position in world space
in vec3 Normal;        // Normal vector
in vec3 ViewDir;       // View direction (fragment to camera)
in vec2 TexCoords;

// Output color
out vec4 FragColor;

// Uniforms
uniform vec3 lightPos;     // Position of the light source
uniform vec3 lightColor;   // Color of the light
uniform vec3 viewPos;      // Camera position

// Ruby material properties
uniform vec3 rubyColor;    // Base ruby color (deep red)
uniform float shininess;   // How shiny the ruby is
uniform float glassiness;  // Glass-like transparency effect
uniform float emissionStrength; // How much light the ruby emits

void main()
{
    // Normalize vectors
    vec3 norm = normalize(Normal);
    vec3 viewDir = normalize(ViewDir);
    vec3 lightDir = normalize(lightPos - FragPos);
    
    // === 1. AMBIENT LIGHTING ===
    // Constant low-level illumination with ruby color
    float ambientStrength = 0.3;
    vec3 ambient = ambientStrength * rubyColor;
    
    // === 2. DIFFUSE LIGHTING ===
    // Light based on surface angle to light source
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = diff * lightColor * rubyColor;
    
    // === 3. SPECULAR HIGHLIGHTS (Shiny surface) ===
    // Phong reflection model for shiny highlights
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), shininess);
    vec3 specular = spec * lightColor;
    
    // === 4. FRESNEL EFFECT (Glass-like edges) ===
    // Makes edges more transparent/reflective like real glass
    float fresnel = pow(1.0 - max(dot(viewDir, norm), 0.0), 3.0);
    fresnel *= glassiness;
    
    // === 5. RIM LIGHTING (Edge glow) ===
    // Glowing effect on edges for magical appearance
    float rimPower = 2.5;
    float rimIntensity = pow(1.0 - max(dot(viewDir, norm), 0.0), rimPower);
    vec3 rimColor = rubyColor * rimIntensity * 1.5;
    
    // === 6. EMISSION (Self-illumination) ===
    // Ruby emits its own red light
    vec3 emission = rubyColor * emissionStrength;
    
    // === 7. COMBINE ALL LIGHTING ===
    // Mix all lighting components together
    vec3 result = ambient + diffuse + specular + rimColor + emission;
    
    // Add fresnel effect (brightens edges)
    result += fresnel * lightColor * 0.5;
    
    // === 8. OUTPUT FINAL COLOR ===
    // Slight transparency for glass-like effect
    float alpha = 0.99 + fresnel * 0.02;  // Increased from 0.95 for less transparency
    FragColor = vec4(result, alpha);
}
