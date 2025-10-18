using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    void Start()
    {
        //  获取选角面板中选择的飞机
        RoleInfo info = DataMgr.Instance.GetNowSelHeroInfo();

        //  初始化飞机数据
        GameObject obj = Instantiate(Resources.Load<GameObject>(info.resName));
        PlayerObject playerobj = obj.AddComponent<PlayerObject>();
        obj.tag = "Player";
        playerobj.speed = info.speed * 20;
        playerobj.maxHp = 10;
        playerobj.nowHp = info.hp;
        playerobj.roundSpeed = 20;

        //  更新界面显示血量
        GamePanel.Instance.ChangeHp(info.hp);

    }

}
