using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class collider
{
    // Mots à ignorer dans le nom (arbres, buissons, herbe...)
    static readonly string[] aIgnorer = { "tree", "arbre", "bush", "grass", "leaf", "plant", "fern" };

    [MenuItem("Outils/Colliders/Ajouter Box (objets simples)")]
    static void AjouterBox() => Ajouter(false);

    [MenuItem("Outils/Colliders/Ajouter Mesh (bâtiments, murs)")]
    static void AjouterMesh() => Ajouter(true);

    static void Ajouter(bool mesh)
    {
        var racines = Selection.gameObjects;
        if (racines.Length == 0) { Debug.LogWarning("Sélectionne un ou plusieurs parents dans la Hierarchy."); return; }

        // 1. Repérer les renderers des LOD > 0 pour les ignorer
        var lodsInutiles = new HashSet<Renderer>();
        foreach (var racine in racines)
            foreach (var lg in racine.GetComponentsInChildren<LODGroup>(true))
            {
                var lods = lg.GetLODs();
                for (int i = 1; i < lods.Length; i++)
                    foreach (var r in lods[i].renderers)
                        if (r != null) lodsInutiles.Add(r);
            }

        int ajoutes = 0, ignores = 0;
        foreach (var racine in racines)
            foreach (var r in racine.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (lodsInutiles.Contains(r)) { ignores++; continue; }
                if (r.GetComponent<Collider>() != null) { ignores++; continue; }
                if (NomIgnore(r.name)) { ignores++; continue; }

                var mf = r.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) { ignores++; continue; }

                if (mesh)
                {
                    var mc = Undo.AddComponent<MeshCollider>(r.gameObject);
                    mc.sharedMesh = mf.sharedMesh;
                }
                else
                {
                    Undo.AddComponent<BoxCollider>(r.gameObject);
                }
                ajoutes++;
            }
        Debug.Log($"Colliders ajoutés : {ajoutes} | ignorés : {ignores}");
    }

    static bool NomIgnore(string nom)
    {
        var n = nom.ToLower();
        foreach (var mot in aIgnorer) if (n.Contains(mot)) return true;
        return false;
    }
}