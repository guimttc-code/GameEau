using UnityEngine;

public class RemoveTopFace : MonoBehaviour
{
    void Start()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        var vertices = mesh.vertices;
        var triangles = new System.Collections.Generic.List<int>(mesh.triangles);

        // Chaque face est faite de 2 triangles → il faut supprimer les indices correspondants.
        // Pour un cube Unity, la face du haut correspond à 2 triangles (indices 8 à 13 en général).
        triangles.RemoveRange(8, 6);

        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
    }
}
