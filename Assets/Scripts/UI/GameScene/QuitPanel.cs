using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPanel : BasePanel<QuitPanel>
{
    public UIButton btnYes;
    public UIButton btnNo;

    public override void Init()
    {
        btnYes.onClick.Add(new EventDelegate(() =>
        {
            SceneManager.LoadScene("BeginScene");
        }));

        btnNo.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
        }));
        HideMe();
    }

}
