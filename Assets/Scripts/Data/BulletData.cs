using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class BulletData 
{
    public List<BulletInfo> bulletInfoList = new List<BulletInfo>();
}

public class BulletInfo
{
    [XmlAttribute]
    public int id;//  子弹id表示,方便使用
    [XmlAttribute]
    public int type; //  子弹移动规则  1-5五种
    [XmlAttribute]
    public float forwardSpeed;//  正朝向 移动速度
    [XmlAttribute]
    public float rightSpeed;//  横向移动速度
    [XmlAttribute]
    public float roundSpeed;//  旋转速度
    [XmlAttribute]
    public string resName;//  子弹特效资源路径
    [XmlAttribute]
    public string deadEffRes;//  子弹销毁时 创建的死亡特效
    [XmlAttribute]
    public float lifeTime;//  子弹出生到销毁的生命 周期时间
}
