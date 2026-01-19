# Ruby Shader - 3D Rendering Project

A realistic ruby gemstone shader implemented in OpenGL/GLSL, demonstrating multiple advanced shader techniques for creating glass-like, glowing gemstone effects.

## ?? Visual Results

The shader creates a realistic ruby with:
- Deep red coloration
- Glass-like transparency with Fresnel effect
- Shiny specular highlights
- Self-illuminating red glow
- Rim lighting for magical appearance
- Smooth rotation animation

## ?? Use Cases

1. **Video Games**
   - Collectible items and power-ups
   - Treasure and loot systems
   - Crafting material visualization
   - Quest objectives and magical artifacts

2. **Jewelry Visualization**
   - Product visualization for e-commerce
   - Virtual try-on applications
   - Jewelry design and prototyping

3. **Simulations & Training**
   - Gemology training software
   - Mining and geology simulations
   - Material science demonstrations

## ?? Technical Implementation

### Shader Techniques Used

#### 1. **Ambient Lighting**
- Provides base illumination using ruby's deep red color
- Ensures the gem is visible even in shadow areas

#### 2. **Diffuse Lighting**
- Calculates light intensity based on surface angle to light source
- Uses dot product of normal and light direction
- Tints the light with ruby color

#### 3. **Specular Highlights (Phong Reflection)**
- Creates shiny, mirror-like reflections
- High shininess value (128) for glass-like appearance
- Uses reflection vector for realistic highlights

#### 4. **Fresnel Effect**
- Simulates glass behavior where edges are more reflective
- Based on view angle - perpendicular surfaces are more transparent
- Formula: `fresnel = pow(1.0 - dot(viewDir, normal), 3.0)`

#### 5. **Rim Lighting**
- Adds glowing effect around edges
- Creates magical, ethereal appearance
- Enhances depth perception

#### 6. **Emission**
- Ruby emits its own red light
- Makes it appear as a magical/enchanted object
- Adjustable emission strength

#### 7. **Transparency/Alpha Blending**
- Slight transparency for glass-like effect
- Combined with Fresnel for realistic edges

### Key Shader Code Snippets

**Fresnel Effect (Glass-like edges):**
```glsl
float fresnel = pow(1.0 - max(dot(viewDir, norm), 0.0), 3.0);
fresnel *= glassiness;
```

**Rim Lighting (Edge glow):**
```glsl
float rimIntensity = pow(1.0 - max(dot(viewDir, norm), 0.0), rimPower);
vec3 rimColor = rubyColor * rimIntensity * 1.5;
```

**Specular Highlights (Shininess):**
```glsl
vec3 reflectDir = reflect(-lightDir, norm);
float spec = pow(max(dot(viewDir, reflectDir), 0.0), shininess);
```

## ?? How to Run

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 (or later) with C# support
- OpenGL-compatible graphics card

### Installation Steps

1. **Clone the repository:**
   ```bash
   git clone [your-repo-url]
   cd Model-Loading
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

### Controls
- **W/A/S/D** - Move camera forward/left/backward/right
- **Q/E** - Move camera down/up
- **Mouse** - Look around
- **Mouse Wheel** - Zoom in/out
- **ESC** - Exit application

## ?? Project Structure

```
Model Loading/
??? Shaders/
?   ??? ruby.vert          # Ruby vertex shader
?   ??? ruby.frag          # Ruby fragment shader (main shader logic)
?   ??? light.vert         # Light cube vertex shader
?   ??? light.frag         # Light cube fragment shader
??? Resources/
?   ??? Ruby.fbx           # 3D ruby model
??? Game.cs                # Main game loop and rendering
??? Shader.cs              # Shader loading and uniform management
??? Model.cs               # 3D model loading (Assimp)
??? Mesh.cs                # Mesh data structure
??? Camera.cs              # Camera system
??? Program.cs             # Entry point
```

## ?? Shader Parameters (Adjustable)

You can modify these values in `Game.cs` to customize the ruby appearance:

- **rubyColor**: `vec3(0.8, 0.1, 0.15)` - Base red color
- **shininess**: `128.0` - How reflective (higher = shinier)
- **glassiness**: `0.6` - Glass effect intensity
- **emissionStrength**: `0.3` - Self-illumination intensity

## ?? Challenges & Solutions

### Challenge 1: Achieving Realistic Glass Appearance
**Problem:** Simple diffuse shading made the ruby look plastic, not glass.

**Solution:** Implemented Fresnel effect to make edges more reflective and transparent, mimicking real glass behavior. Combined with specular highlights for shininess.

### Challenge 2: Making the Ruby Stand Out
**Problem:** Ruby looked flat and didn't have the magical quality needed.

**Solution:** Added rim lighting and emission to create an inner glow effect, making it appear magical and valuable.

### Challenge 3: Color Balance
**Problem:** Ruby was either too dark or too bright.

**Solution:** Carefully balanced ambient, diffuse, and emission components. Added adjustable parameters for fine-tuning.

### Challenge 4: Matrix Multiplication Order
**Problem:** Initial rendering had objects appearing in wrong positions.

**Solution:** Corrected matrix multiplication order (projection * view * model) and set transpose parameter to `false` in OpenGL calls.

### Challenge 5: Transparency Rendering
**Problem:** Transparency wasn't working correctly.

**Solution:** Enabled GL_BLEND and set proper blending functions (`SrcAlpha`, `OneMinusSrcAlpha`).

## ?? Technologies Used

- **OpenGL 4.2** - Graphics API
- **GLSL 4.20** - Shading language
- **OpenTK** - .NET OpenGL bindings
- **Assimp** - 3D model loading
- **C# / .NET 8** - Programming language/framework

## ?? Author

[Your Name]

## ?? License

This project is created for educational purposes as part of a 3D Rendering course.

## ?? Acknowledgments

- Ruby 3D model created by [Your Name]
- Course: 3D Rendering [Course Code]
- OpenTK and Assimp communities for excellent documentation
