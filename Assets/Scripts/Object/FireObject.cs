using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_Pos_Type
{
    Top,
    TopLeft,
    TopRight,
    Left,
    Right,
    Bottom,
    BottomLeft,
    BottomRight,
}

public class FireObject : MonoBehaviour
{
    public E_Pos_Type type;

    private Vector3 screenPos;
    //  散射时选定一颗子弹的初始方向,方便其他子弹的方向变化
    private Vector3 initDir;

    private FireInfo fireInfo;
    private int nowNum;
    private float nowCD;
    private float nowDelay;
    //  当前组开火的子弹数据
    private BulletInfo nowBulletInfo;
    //  散射时的角度
    private float changeAngle;
    //  散射时用于临时记录子弹的方向
    private Vector3 nowDir;


    void Update()
    {
        //  不断更新开火点位置,主要是适应屏幕尺寸改变的时候,但感觉进游戏后改尺寸很少见
        UpdatePos();
        //  每帧都判断是否更新开火点的开火数据,开火数据包括:发射类型以及子弹类型
        ResetFireInfo();
        //  检测开火
        UpdateFire();
    }

    private void UpdatePos()
    {
        //  获得飞机同面的z轴距离
        //print(Camera.main.WorldToScreenPoint(PlayerObject.Instance.transform.position));
        //  z:329
        screenPos.z = 329;
        switch (type)
        {
            case E_Pos_Type.Top:
                screenPos.y = Screen.height;
                screenPos.x = Screen.width / 2;

                initDir = Vector3.right;
                break;
            case E_Pos_Type.TopLeft:
                screenPos.y = Screen.height;
                screenPos.x = 0;

                initDir = Vector3.right;
                break;
            case E_Pos_Type.TopRight:
                screenPos.y = Screen.height;
                screenPos.x = Screen.width;

                initDir = Vector3.left;
                break;
            case E_Pos_Type.Left:
                screenPos.y = Screen.height / 2;
                screenPos.x = 0;

                initDir = Vector3.right;
                break;
            case E_Pos_Type.Right:
                screenPos.y = Screen.height / 2;
                screenPos.x = Screen.width;

                initDir = Vector3.left;
                break;
            case E_Pos_Type.Bottom:
                screenPos.y = 0;
                screenPos.x = Screen.width / 2;

                initDir = Vector3.right;
                break;
            case E_Pos_Type.BottomLeft:
                screenPos.y = 0;
                screenPos.x = 0;

                initDir = Vector3.right;
                break;
            case E_Pos_Type.BottomRight:
                screenPos.y = 0;
                screenPos.x = Screen.width;

                initDir = Vector3.left;
                break;
        }
        transform.position = Camera.main.ScreenToWorldPoint(screenPos);
    }

    //  重置当前发射点的子弹信息
    private void ResetFireInfo()
    {
        //  只有当cd和数量都为0时,才认为需要重新获取我们的发射点数据
        if (nowCD != 0 && nowDelay != 0) return;

        if (fireInfo != null)
        {
            //  应该是要一组发完才能开始记延迟吧?这里是一开始就直接倒计时了,也可以
            nowDelay -= Time.deltaTime;
            //  还在组间休息
            if (nowDelay > 0)
            {
                return;
            }
        }



        //  还是要拿出数据先
        List<FireInfo> list = DataMgr.Instance.fireData.fireInfoList;

        //  由于不能直接改变数据,所以需要临时变量来存储
        fireInfo = list[Random.Range(0, list.Count)];
        nowNum = fireInfo.num;
        nowCD = fireInfo.cd;
        nowDelay = fireInfo.delay;

        //  获取子弹类型的区间
        string[] strs = fireInfo.ids.Split(",");
        int beginID = int.Parse(strs[0]);
        int endID = int.Parse(strs[1]);
        //  随机获取该类型的子弹数据
        int randomBulletID = Random.Range(beginID, endID);
        //  一个开火点一次只是一种子弹数据
        nowBulletInfo = DataMgr.Instance.bulletData.bulletInfoList[randomBulletID - 1];
        //  散射情况
        if(fireInfo.type == 2)
        {
            switch (type)
            {
                case E_Pos_Type.BottomLeft:
                case E_Pos_Type.BottomRight:
                case E_Pos_Type.TopLeft:
                case E_Pos_Type.TopRight:
                    changeAngle = 90f / (nowNum + 1);   //为什么要+1?,不太理解
                    break;
                case E_Pos_Type.Top:
                case E_Pos_Type.Left:
                case E_Pos_Type.Right:
                case E_Pos_Type.Bottom:
                    changeAngle = 180f / (nowNum + 1);
                    break;

            }
        }
    }

    //  检测开火
    private void UpdateFire()
    {
        //  当前不需要发射子弹
        if (nowCD == 0 && nowNum == 0) return;

        nowCD -= Time.deltaTime;
        if (nowCD > 0) return;

        GameObject bullet;
        BulletObject bulletObj;
        switch (fireInfo.type)
        {
            case 1:
                bullet = Instantiate(Resources.Load<GameObject>(nowBulletInfo.resName));
                //  添加并获得子弹脚本
                bulletObj = bullet.AddComponent<BulletObject>();
                //  初始化子弹信息
                bulletObj.InitInfo(nowBulletInfo);
                bullet.transform.position = transform.position;
                //  转向玩家
                bullet.transform.rotation = Quaternion.LookRotation(PlayerObject.Instance.transform.position - bullet.transform.position);

                //  表示已经发射一颗子弹
                --nowNum;
                nowCD = nowNum == 0 ? 0 : fireInfo.cd;
                break;
            case 2:
                //  散射没有CD
                if(fireInfo.cd == 0)
                {
                    for(int i = 0; i < nowNum; i++)
                    {
                        bullet = Instantiate(Resources.Load<GameObject>(nowBulletInfo.resName));
                        //  添加并获得子弹脚本
                        bulletObj = bullet.AddComponent<BulletObject>();
                        //  初始化子弹信息
                        bulletObj.InitInfo(nowBulletInfo);
                        bullet.transform.position = transform.position;

                        nowDir = Quaternion.AngleAxis(changeAngle * i, Vector3.up) * initDir;
                        bullet.transform.rotation = Quaternion.LookRotation(nowDir);
                    }

                    nowCD = nowNum = 0;
                }
                //  散射有CD
                else
                {
                    bullet = Instantiate(Resources.Load<GameObject>(nowBulletInfo.resName));
                    //  添加并获得子弹脚本
                    bulletObj = bullet.AddComponent<BulletObject>();
                    //  初始化子弹信息
                    bulletObj.InitInfo(nowBulletInfo);
                    bullet.transform.position = transform.position;

                    nowDir = Quaternion.AngleAxis(changeAngle * (fireInfo.num - nowNum), Vector3.up) * initDir;
                    bullet.transform.rotation = Quaternion.LookRotation(nowDir);

                    //  表示已经发射一颗子弹
                    --nowNum;
                    nowCD = nowNum == 0 ? 0 : fireInfo.cd;
                }
                break;
        }
    }
}
