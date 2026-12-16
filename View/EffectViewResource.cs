using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "GameResource/EffectResource", fileName = "EffectResource")]
public class EffectViewResource : ScriptableObject
{   
    [SerializeField] public string EffectViewJson;

    [SerializeField] public string[] prefabPath = { "Assets/_Game/Effect/ViewPrefab/" };

    [SerializeField]
    GameObject defaultEffectViewprefabs;
    
    [SerializeField]
    List<EffectViewInfo> effectViewInfos = new List<EffectViewInfo>();
    
    [SerializeField]
    List<GameObject> effectViewprefabs = new List<GameObject>();
    
    public GameObject GetEffectViewPrefab(string effectId)
    {
        string prefabName = effectViewInfos.FirstOrDefault(x => x.id == effectId)?.prefabName;
        if (prefabName == null) return null;
        GameObject? result = effectViewprefabs.FirstOrDefault(x => x.name == prefabName);
        return result;
    }
    
    public EffectViewInfo GetEffectViewInfo(string id)
    {
        return effectViewInfos.SingleOrDefault(m => m.id == id);
    }
}
