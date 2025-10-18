using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    private static PlayerObject instance;
    public static PlayerObject Instance => instance;

    public int nowHp;
    public int maxHp;

    public int speed;
    public int roundSpeed;

    private Quaternion targetQ;
    private float hValue;
    private float vValue;

    public bool isDead;

    //  射线检测信息
    public RaycastHit hitInfo;

    //  当前世界坐标系转屏幕上的点
    private Vector3 nowPos;
    //  位移前玩家的位置
    private Vector3 frontPos;

    private void Awake()
    {
        instance = this;
    }
    void Update()
    {
        if(isDead) return;

        //  旋转
        //  这个+Raw之后就不是渐变的值了,直接就是-1,0,1,防止产生延迟
        hValue = Input.GetAxisRaw("Horizontal");
        vValue = Input.GetAxisRaw("Vertical");
        if(hValue == 0)
        {
            targetQ = Quaternion.identity;
        }
        else
        {
            targetQ = hValue < 0 ? Quaternion.AngleAxis(20, Vector3.forward) : Quaternion.AngleAxis(-20, Vector3.forward);
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, targetQ, roundSpeed * Time.deltaTime);

        //  移动前先记录这次位置
        frontPos = transform.position;
        //  移动
        //  左右移动因为有旋转的因素,所以要以世界坐标移动
        transform.Translate(vValue * Vector3.forward * Time.deltaTime * speed);
        transform.Translate(hValue * Vector3.right * Time.deltaTime * speed, Space.World);

        //  然后判断极限区域,左下角为(0,0)
        nowPos = Camera.main.WorldToScreenPoint(transform.position);
        //  左右溢出
        if(nowPos.x < 0 || nowPos.x >= Screen.width)
        {
            transform.position = new Vector3(frontPos.x, transform.position.y, transform.position.z);
        }
        //  上下溢出
        if (nowPos.y < 0 || nowPos.y >= Screen.height)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, frontPos.z);
        }

        //  射线检测消除
        if (Input.GetMouseButtonDown(0))
        {
            if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo, 1000, 1  << LayerMask.NameToLayer("Bullet")))
            {
                BulletObject bulletObj = hitInfo.transform.GetComponent<BulletObject>();
                bulletObj.Dead();
            }
        }
    }

    public void Dead()
    {
        isDead = true;
        GameOverPanel.Instance.ShowMe();
    }

    public void Wound()
    {
        if (isDead) return;

        nowHp--;
        GamePanel.Instance.ChangeHp(nowHp);
        if (nowHp <= 0)
        {
            Dead();
        }

    }
}
