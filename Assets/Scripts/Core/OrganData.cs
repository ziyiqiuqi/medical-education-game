using UnityEngine;
using System;

/// <summary>
/// 器官数据 - 定义单个器官的属性和信息
/// </summary>
[System.Serializable]
public class OrganData
{
    [SerializeField] private string organId;
    [SerializeField] private string organName;
    [SerializeField] private string organNameEnglish;
    [SerializeField] private string description;
    [SerializeField] private string system; // 所属系统 (呼吸系统、循环系统等)
    [SerializeField] private Vector3 correctPosition;
    [SerializeField] private Quaternion correctRotation;
    [SerializeField] private int points;

    public string OrganId => organId;
    public string OrganName => organName;
    public string OrganNameEnglish => organNameEnglish;
    public string Description => description;
    public string System => system;
    public Vector3 CorrectPosition => correctPosition;
    public Quaternion CorrectRotation => correctRotation;
    public int Points => points;

    public OrganData(
        string id, 
        string name, 
        string nameEn, 
        string desc, 
        string sys,
        Vector3 pos, 
        Quaternion rot, 
        int pts
    )
    {
        organId = id;
        organName = name;
        organNameEnglish = nameEn;
        description = desc;
        system = sys;
        correctPosition = pos;
        correctRotation = rot;
        points = pts;
    }
}

/// <summary>
/// 器官配置数据库 - 管理所有器官的信息
/// </summary>
public class OrganDatabase : ScriptableObject
{
    [SerializeField] private OrganData[] organs;

    public OrganData[] GetAllOrgans() => organs;
    
    public OrganData GetOrganById(string id)
    {
        foreach (var organ in organs)
        {
            if (organ.OrganId == id)
                return organ;
        }
        return null;
    }

    public OrganData[] GetOrgansBySystem(string system)
    {
        var result = new System.Collections.Generic.List<OrganData>();
        foreach (var organ in organs)
        {
            if (organ.System == system)
                result.Add(organ);
        }
        return result.ToArray();
    }
}
