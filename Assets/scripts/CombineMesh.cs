using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;




[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CombineMesh : MonoBehaviour
{
    void Start()
    {

    }


    public void combineMeshes()
    {
        CombineInstance[] combine = new CombineInstance[transform.childCount];
        int index = 0;
        foreach (Transform child in gameObject.transform)
        {
            MeshFilter filter = child.GetComponent<MeshFilter>();
            combine[index].mesh = filter.sharedMesh;
            combine[index].transform = child.localToWorldMatrix;
            child.gameObject.SetActive(false); index++;
        }
        Mesh mesh = new Mesh();
        mesh.name = gameObject.name + "_Combined";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.CombineMeshes(combine, false, true);
        transform.GetComponent<MeshFilter>().sharedMesh = SaveMeshAsAsset(mesh, mesh.name);

    }


    public Mesh SaveMeshAsAsset(Mesh mesh, string assetName)
    {
        const string folder = "Assets/CombinedMeshes";

        // Create folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets", "CombinedMeshes");
        }

        // Ensure unique asset path
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(
            Path.Combine(folder, assetName + ".asset"));

        // Save mesh
        AssetDatabase.CreateAsset(mesh, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
    }

}

#endif

#if UNITY_EDITOR
[CustomEditor(typeof(CombineMesh))]
public class CombineMeshEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CombineMesh combiner = (CombineMesh)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Combine Meshes"))
        {
            combiner.combineMeshes();
        }
    }
}
#endif
