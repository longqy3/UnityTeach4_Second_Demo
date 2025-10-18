using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

/// <summary>
/// 发射点集合
/// </summary>
public class FireData 
{
    public List<FireInfo> fireInfoList = new List<FireInfo>();
}

/// <summary>
/// 单个发射点信息
/// </summary>
public class FireInfo
{
    [XmlAttribute]
    public int id;//发射点id,方便配置
    [XmlAttribute]
    public int type;//发射点类型  是散弹还是按顺序发射  1顺序  2散弹
    [XmlAttribute]
    public int num;//数量 该组子弹有多少颗
    [XmlAttribute]
    public float cd;//每颗子弹的发射间隔时间
    [XmlAttribute]
    public string ids;//一组子弹里关联的子弹id  自己定规则,  1,10 代表是1-10id的子弹数据,随机取
    [XmlAttribute]
    public float delay;//每组子弹的间隔时间
}
