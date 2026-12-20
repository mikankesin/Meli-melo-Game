using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnablePrefabs", menuName = "Scriptable Objects/SpawnablePrefabs")]
public class SpawnablePrefabs : ScriptableObject
{
    [SerializeField]
    private List<GameObject> _prefabs;
    public List<GameObject> Prefabs => _prefabs;
}
