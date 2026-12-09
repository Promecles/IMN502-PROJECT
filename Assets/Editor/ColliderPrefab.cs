using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CollidersPrefabs
{
    static readonly string[] aIgnorer = { "tree", "arbre", "bush", "grass", "leaf", "plant", "fern" };

    [MenuItem("Outils/Colliders/Prefabs du dossier : Box")]
    static void Box() => Traiter(false);

    [MenuItem("Outils/Colliders/Prefabs du dossier : Mesh")]
    static void MeshC() => Traiter(true);

    static void Traiter(bool mesh)
    {
        var dossiers = Selection.GetFiltered<Object>(SelectionMode.Assets)
            .Select(AssetDatabase.GetAssetPath)
            .Where(AssetDatabase.IsValidFolder).ToArray();
        if (dossiers.Length == 0)
        {
            Debug.LogWarning("Sélectionne un ou plusieurs DOSSIERS dans la fenêtre Project.");
            return;
        }

        var guids = AssetDatabase.FindAssets("t:Prefab", dossiers);
        int prefabs = 0, ajoutes = 0;

        foreach (var guid in guids)
        {
            var chemin = AssetDatabase.GUIDToAssetPath(guid);
            var racine = PrefabUtility.LoadPrefabContents(chemin);
            int n = AjouterSurRacine(racine, mesh);
            if (n > 0)
            {
                PrefabUtility.SaveAsPrefabAsset(racine, chemin);
                prefabs++;
                ajoutes += n;
            }
            PrefabUtility.UnloadPrefabContents(racine);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"{prefabs} prefabs modifiés sur {guids.Length}, {ajoutes} colliders ajoutés.");
    }

    static int AjouterSurRacine(GameObject racine, bool mesh)
    {
        var lodsInutiles = new HashSet<Renderer>();
        foreach (var lg in racine.GetComponentsInChildren<LODGroup>(true))
        {
            var lods = lg.GetLODs();
            for (int i = 1; i < lods.Length; i++)
                foreach (var r in lods[i].renderers)
                    if (r != null) lodsInutiles.Add(r);
        }

        int n = 0;
        foreach (var r in racine.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (lodsInutiles.Contains(r)) continue;
            if (r.GetComponent<Collider>() != null) continue;
            if (NomIgnore(r.name) || NomIgnore(racine.name)) continue;

            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) continue;

            if (mesh) r.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            else r.gameObject.AddComponent<BoxCollider>();
            n++;
        }
        return n;
    }

    static bool NomIgnore(string nom)
    {
        var s = nom.ToLower();
        return aIgnorer.Any(m => s.Contains(m));
    }
}