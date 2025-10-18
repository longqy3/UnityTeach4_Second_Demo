using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankItem : MonoBehaviour
{
    public UILabel labRank;
    public UILabel labName;
    public UILabel labTime;

    public void InitInfo(int rank, string name,  int time)
    {
        labRank.text = rank.ToString();
        labName.text = name;

        string temp = "";
        if(time / 3600 > 0)
        {
            temp += time / 3600 + "h";
        }
        if(time % 3600 / 60 > 0 || temp != "")
        {
            temp += time % 3600 / 60 + "m";
        }
        temp += time % 60 + "s";
        labTime.text = temp;

    }
}
