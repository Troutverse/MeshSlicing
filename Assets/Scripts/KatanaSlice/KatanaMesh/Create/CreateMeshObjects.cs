using UnityEngine;

namespace KatanaSlice.KatanaMesh.Create
{
    public static class CreateMeshObjects
    {
        public static GameObject CreateMeshObject(Mesh mesh, string name, Transform parent)
        {
            GameObject obj = new GameObject(name);
            obj.transform.position = parent.position;
            obj.transform.rotation = parent.rotation;
            obj.transform.localScale = parent.localScale;

            MeshFilter mf = obj.AddComponent<MeshFilter>();
            mf.mesh = mesh;

            MeshRenderer mr = obj.AddComponent<MeshRenderer>();
            mr.material = parent.GetComponent<MeshRenderer>().material;

            MeshCollider mc = obj.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
            mc.convex = false;

            return obj;
        }
    }
}
