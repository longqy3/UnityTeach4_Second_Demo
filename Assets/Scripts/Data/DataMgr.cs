using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DataMgr 
{
    private static DataMgr instance = new DataMgr();
    public static DataMgr Instance => instance;

    //  音乐数据
    public MusicData musicData;

    //  排行榜数据
    public RankData rankData;

    //  角色数据
    public RoleData roleData;
    //  当前选择的角色编号,写在这里是因为GameScene场景上也需要用到,防止切场景的时候无法用这个编号,所以写在静态类里面
    public int nowSelHeroIndex;

    //  子弹数据
    public BulletData bulletData;

    //  发射点数据
    public FireData fireData;

    private DataMgr()
    {
        //  读取音乐数据
        musicData = XmlDataMgr.Instance.LoadData(typeof(MusicData), "MusicData") as MusicData;

        //  排行榜数据
        rankData = XmlDataMgr.Instance.LoadData(typeof(RankData), "RankData") as RankData;

        //  角色数据
        roleData = XmlDataMgr.Instance.LoadData(typeof(RoleData), "RoleData") as RoleData;

        //  子弹数据
        bulletData = XmlDataMgr.Instance.LoadData(typeof(BulletData), "BulletData") as BulletData;

        //  发射点数据
        fireData = XmlDataMgr.Instance.LoadData(typeof(FireData), "FireData") as FireData;
    }

    #region 音乐音效相关
    public void SaveMusicData()
    {
        XmlDataMgr.Instance.SaveData(musicData, "MusicData");
    }

    public void SetMusicIsOpen(bool isOpen)
    {
        //  先改数据的
        musicData.musicIsOpen = isOpen;

        //  再改实际控制的
        BKMusic.Instance.SetBKAudioIsOpen(isOpen);
    }

    public void SetMusicValue(float value)
    {
        musicData.musicValue = value;
        BKMusic.Instance.SetBKAudioValue(value);
    }

    public void SetSoundIsOpen(bool isOpen)
    {
        musicData.soundIsOpen = isOpen;
    }

    public void SetSoundValue(float value)
    {
        musicData.soundValue = value;
    }
    #endregion

    #region 排行榜相关
    //  这个是加数据到后端容器上的
    public void AddRankData(string name, int time)
    {
        //  单条数据
        RankInfo info = new RankInfo();
        info.name = name;
        info.time = time;
        rankData.rankList.Add(info);

        //  排序
        rankData.rankList.Sort((a, b) =>
        {
            //  这里返回值的关系忘了
            if (a.time > b.time)
            {
                return -1;
            }
            return 1;
        });
        //  删除20以后的
        if (rankData.rankList.Count > 20)
        {
            rankData.rankList.RemoveAt(20);
            //  批量的时候,但貌似不会批量增加
            //rankData.rankList.RemoveRange(20, rankData.rankList.Count - 20);
        }
    }
    #endregion

    #region 玩家数据相关
    /// <summary>
    /// 提供给外部直接获取当前选角的数据
    /// </summary>
    /// <returns></returns>
    public RoleInfo GetNowSelHeroInfo()
    {
        return roleData.roleList[nowSelHeroIndex];
    }
    #endregion
}
