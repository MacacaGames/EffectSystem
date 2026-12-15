using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "GameResource/EffectResource", fileName = "EffectResource")]
public class EffectResource : ScriptableObject
{   
    [SerializeField] public string EffectViewJson;

    [SerializeField] public string[] prefabPath = { "Assets/_Game/Effect/ViewPrefab/" };

    [SerializeField]
    GameObject defaultEffectViewprefabs;
    [SerializeField]
    List<GameObject> effectViewprefabs = new List<GameObject>();

    public GameObject GetEffectViewPrefab(string prefabName)
    {
        if (effectViewprefabs == null || effectViewprefabs.Count < 1)
        {
            return defaultEffectViewprefabs;
        }
        return effectViewprefabs.SingleOrDefault(m => m.name == prefabName);
    }
}
