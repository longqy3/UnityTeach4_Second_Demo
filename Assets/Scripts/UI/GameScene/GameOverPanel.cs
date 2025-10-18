using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverPanel : BasePanel<GameOverPanel>
{
    public UILabel labTime;
    public UIInput inputName;
    public UIButton btnSure;

    private int endTime;
    public override void Init()
    {
        btnSure.onClick.Add(new EventDelegate(() =>
        {
            //  保存数据到排行榜中
            DataMgr.Instance.AddRankData(inputName.value, endTime);
            SceneManager.LoadScene("BeginScene");
        }));

        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();

        endTime = (int)GamePanel.Instance.nowTime;
        labTime.text = GamePanel.Instance.labTime.text;
    }

}
