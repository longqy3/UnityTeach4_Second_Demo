using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    public UIButton btnClose;
    public UILabel labTime;
    public List<GameObject> hpObjs;

    public float nowTime = 0;

    public override void Init()
    {
        btnClose.onClick.Add(new EventDelegate(() =>
        {
            //  显示确认退出面板
            QuitPanel.Instance.ShowMe();
        }));
        ChangeHp(5);
    }

    private void Update()
    {
        nowTime += Time.deltaTime;
        labTime.text = "";
        if ((int)nowTime / 3600 > 0)
        {
            labTime.text += (int)nowTime / 3600 + "h";
        }
        if ((int)nowTime % 3600 / 60 > 0 || labTime.text != "")
        {
            labTime.text += (int)nowTime % 3600 / 60 + "m";
        }
        labTime.text += (int)nowTime % 60 + "s";
    }

    public void ChangeHp(int hp)
    {
        for(int i = 0; i <  hpObjs.Count; i++)
        {
            hpObjs[i].SetActive(i <  hp);
        }
    }
}
