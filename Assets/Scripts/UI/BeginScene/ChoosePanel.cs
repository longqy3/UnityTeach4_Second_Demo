using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChoosePanel : BasePanel<ChoosePanel>
{
    public UIButton btnClose;
    public UIButton btnLeft;
    public UIButton btnRight;
    public UIButton btnStart;

    //  模型父对象
    public Transform heroPos;

    //  下方属性
    public List<GameObject> hpObjs;
    public List<GameObject> speedObjs;
    public List<GameObject> volumeObjs;

    //  当前飞机对象
    public GameObject airPlaneObj;

    public float time;
    public bool isSel;
    public override void Init()
    {
        //  关闭
        btnClose.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
            BeginPanel.Instance.ShowMe();
        }));
        //  左边切换选角按钮
        btnLeft.onClick.Add(new EventDelegate(() =>
        {
            --DataMgr.Instance.nowSelHeroIndex;
            if(DataMgr.Instance.nowSelHeroIndex < 0)
            {
                DataMgr.Instance.nowSelHeroIndex = DataMgr.Instance.roleData.roleList.Count - 1;
            }
            ChangeNowHero();
        }));
        //  右边切换选角按钮
        btnRight.onClick.Add(new EventDelegate(() =>
        {
            ++DataMgr.Instance.nowSelHeroIndex;
            if (DataMgr.Instance.nowSelHeroIndex >= DataMgr.Instance.roleData.roleList.Count)
            {
                DataMgr.Instance.nowSelHeroIndex = 0;
            }
            ChangeNowHero();
        }));
        //  关闭按钮
        btnStart.onClick.Add(new EventDelegate(() =>
        {
            SceneManager.LoadScene("GameScene");
        }));

        HideMe();
    }

    private void Update()
    {
        //  上下浮动
        time += Time.deltaTime;
        heroPos.Translate(Vector3.up * Mathf.Sin(time) * 0.0005f, Space.World);

        //  按住鼠标左右旋转
        if (Input.GetMouseButtonDown(0))
        {
            //  这里要么改UI摄像机主摄像机,要么通过变量关联UI摄像机,需要通过UI摄像机继续射线检测的
            if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition),
                                100,
                                1 << LayerMask.NameToLayer("UI")))
            {
                isSel = true;
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            isSel = false;
        }
        if (Input.GetMouseButton(0) && isSel)
        {
            heroPos.rotation *= Quaternion.AngleAxis(Input.GetAxis("Mouse X") * -10, Vector3.up);
        }
    }

    private void ChangeNowHero()
    {
        //  先删除
        DestroyObj();

        //  得到选择的英雄数据
        RoleInfo info = DataMgr.Instance.GetNowSelHeroInfo();
        //  创建新模型
        airPlaneObj = Instantiate(Resources.Load<GameObject>(info.resName));
        //  设置父对象
        airPlaneObj.transform.SetParent(heroPos, false);
        //  设置位置,角度,缩放
        airPlaneObj.transform.localPosition = Vector3.zero;
        airPlaneObj.transform.localRotation = Quaternion.identity;
        airPlaneObj.transform.localScale = Vector3.one * info.scale;
        //  层级
        airPlaneObj.layer = LayerMask.NameToLayer("UI");

        //  设置属性
        for(int i = 0; i < 10; i++)
        {
            hpObjs[i].SetActive(i < info.hp);
            speedObjs[i].SetActive(i < info.speed);
            volumeObjs[i].SetActive(i < info.volume);
        }
    }

    private void DestroyObj()
    {
        if (airPlaneObj == null) return;

        Destroy(airPlaneObj);
        airPlaneObj = null;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        DataMgr.Instance.nowSelHeroIndex = 0;
        ChangeNowHero();
    }

    public override void HideMe()
    {
        base.HideMe();
        DestroyObj();
    }
}
