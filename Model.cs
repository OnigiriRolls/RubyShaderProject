using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Assimp;
using AssimpMesh = Assimp.Mesh;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.IO;

namespace Hello_Triangle
{
    public static class Extensions
    {
        public static Vector3 ConvertAssimpVector3(this Vector3D AssimpVector)
        {
            // Reinterpret the assimp vector into an OpenTK vector.
            return Unsafe.As<Vector3D, Vector3>(ref AssimpVector);
        }

    }

    internal class Model
    {
        private List<Mesh> meshes;
        private string directory;
        private List<Texture> texturesLoaded;

        public Model(string path)
        {
            texturesLoaded = new List<Texture>();
            LoadModel(path);
        }
        public void Draw(Shader shader)
        {
            foreach (Mesh mesh in meshes)
            {
                mesh.Draw(shader);
            }
        }

        private void LoadModel(string path)
        {
            AssimpContext importer = new AssimpContext();

            LogStream logstream = new LogStream(delegate (String msg, String userData)
            {
                Debug.WriteLine(msg);
            });
            logstream.Attach();

            Scene scene = importer.ImportFile(path, PostProcessSteps.Triangulate);

            if (scene == null || scene.SceneFlags.HasFlag(SceneFlags.Incomplete) || scene.RootNode == null)
            {
                Console.WriteLine("Unable to load model from: " + path);
                return;
            }
            meshes = new List<Mesh>();
            directory = path.Substring(0, path.LastIndexOf('/'));
            ProcessNode(scene.RootNode, scene);
            importer.Dispose();

        }


        private void ProcessNode(Node node, Scene scene)
        {
            // Process each mesh located at the current node
            for (int i = 0; i < node.MeshCount; i++)
            {
                AssimpMesh mesh = scene.Meshes[node.MeshIndices[i]];
                meshes.Add(ProcessMesh(mesh, scene));
            }

            for (int i = 0; i < node.ChildCount; i++)
            {
                ProcessNode(node.Children[i], scene);
            }
        }

        private Mesh ProcessMesh(AssimpMesh mesh, Scene scene)
        {
            // Data to fill
            List<Vertex> vertices = new List<Vertex>();
            List<int> indices = new List<int>();
            List<Texture> textures = new List<Texture>();


            // Walk through each of the mesh's vertices
            for (int i = 0; i < mesh.VertexCount; i++)
            {
                Vertex vertex = new Vertex();

                // Positions
                vertex.Position = mesh.Vertices[i].ConvertAssimpVector3();  //transformedPosition;

                // Normals
                if (mesh.HasNormals)
                {
                    vertex.Normal = mesh.Normals[i].ConvertAssimpVector3(); //transformedNormal;
                }

                // Texture coordinates
                if (mesh.HasTextureCoords(0)) // Does the mesh contain texture coordinates?
                {
                    Vector2 vec;
                    vec.X = mesh.TextureCoordinateChannels[0][i].X;
                    vec.Y = mesh.TextureCoordinateChannels[0][i].Y;
                    vertex.TexCoords = vec;

                }
                else vertex.TexCoords = new Vector2(0.0f, 0.0f);

                vertices.Add(vertex);
            }

            for (int i = 0; i < mesh.FaceCount; i++)
            {
                Face face = mesh.Faces[i];
                for (int j = 0; j < face.IndexCount; j++)
                    indices.Add(face.Indices[j]);
            }

            // process materials
            Material material = scene.Materials[mesh.MaterialIndex];

            // 1. diffuse maps
            List<Texture> diffuseMaps = loadMaterialTextures(material, TextureType.Diffuse, "texture_diffuse");
            textures.AddRange(diffuseMaps);
            // 2. specular maps
            List<Texture> specularMaps = loadMaterialTextures(material, TextureType.Specular, "texture_specular");
            textures.AddRange(specularMaps);

            return new Mesh(vertices.ToArray(), indices.ToArray(), textures);
        }

        private List<Texture> loadMaterialTextures(Material mat, TextureType type, string typeName)
        {
            List<Texture> textures = new List<Texture>();

            for (int i = 0; i < mat.GetMaterialTextureCount(type); i++)
            {
                TextureSlot str;
                mat.GetMaterialTexture(type, i, out str);
                string filename = Path.Combine(directory, str.FilePath);
                // check if texture was loaded before and if so, continue to next iteration: skip loading a new texture
                bool skip = false;
                for (int j = 0; j < texturesLoaded.Count; j++)
                {

                    if (texturesLoaded[j].Path.CompareTo(filename) == 0)
                    {
                        textures.Add(texturesLoaded[j]);
                        skip = true; // a texture with the same filepath has already been loaded, continue to next one. (optimization)
                        break;
                    }
                }
                if (!skip)
                {   // if texture hasn't been loaded already, load it
                    Texture texture = new Texture(filename, typeName);
                    textures.Add(texture);
                    texturesLoaded.Add(texture);  // store it as texture loaded for entire model, to ensure we won't unnecessary load duplicate textures.
                }
            }
            return textures;
        }
    }
}

