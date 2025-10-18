using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginPanel : BasePanel<BeginPanel>
{
    public UIButton btnStart;
    public UIButton btnRank;
    public UIButton btnSetting;
    public UIButton btnQuit;
    public override void Init()
    {
        //  开始按钮,跳到选角界面
        btnStart.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
            ChoosePanel.Instance.ShowMe();
        }));

        //  排行榜
        btnRank.onClick.Add(new EventDelegate(() =>
        {
            RankPanel.Instance.ShowMe();
        }));

        //  设置
        btnSetting.onClick.Add(new EventDelegate(() =>
        {
            SettingPanel.Instance.ShowMe();
        }));

        //  退出游戏
        btnQuit.onClick.Add(new EventDelegate(() =>
        {
            Application.Quit();
        }));
    }
}
