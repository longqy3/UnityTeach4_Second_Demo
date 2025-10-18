using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    //  这个ScrollView没搞好,当初学不懂,现在不会搞了,等以后看看UGUI的情况再搞
    public UIButton btnClose;
    public UIScrollView svList;

    //  存储本地排行榜数据
    private List<RankItem> itemList = new List<RankItem>();
    public override void Init()
    {
        btnClose.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
        }));
        //for(int i = 0; i < 7; i++)
        //{
        //    DataMgr.Instance.AddRankData("测试" + i, Random.Range(20, 5000));
        //}

        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();

        //  更新排行榜信息
        List<RankInfo> list = DataMgr.Instance.rankData.rankList;
        //  根据数据更新面板上组合控件的信息
        //  组合控件数量只会增加,不会减少,因为玩家只会玩游戏增加数据,无法删除数据
        for(int i = 0; i < list.Count; i++)
        {
            //  如果面板上已经存在组合控件,直接更新
            //  这个没搞懂,好像懂了,就是之前创建过的组件不删除,直接改里面的数据就行了,这样好像不如直接创建20条空数据?
            if (itemList.Count > i)
            {
                itemList[i].InitInfo(i + 1, list[i].name, list[i].time);
            }
            else
            {
                //  创建预设体,设置父对象与本地坐标,获取预设体上的脚本,初始化数据,添加到List
                GameObject obj = Instantiate(Resources.Load<GameObject>("UI/rankItem"));
                obj.transform.SetParent(svList.transform, false);
                obj.transform.localPosition = new Vector3(43, 80 - i * 40, 0);
                RankItem item = obj.GetComponent<RankItem>();
                item.InitInfo(i + 1, list[i].name, list[i].time);
                itemList.Add(item);
            }
        }
    }

}
