using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

/// <summary>
/// 所有角色数据
/// </summary>
public class RoleData
{
    public List<RoleInfo> roleList = new List<RoleInfo>();
}

/// <summary>
/// 单个角色数据
/// </summary>
public class RoleInfo
{
    [XmlAttribute]
    public int hp;
    [XmlAttribute]
    public int speed;
    [XmlAttribute]
    public int volume;
    //  资源路径
    [XmlAttribute]
    public string resName;
    [XmlAttribute]
    //  选角面板时使用的模型缩放大小
    public float scale;
}
