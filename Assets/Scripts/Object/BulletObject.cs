using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObject : MonoBehaviour
{
    public BulletInfo info;
    public float time;

    //private void Start()
    //{
    //    InitInfo(DataMgr.Instance.bulletData.bulletInfoList[16]);
    //}
    public void InitInfo(BulletInfo info)
    {
        this.info = info;
        //Destroy(gameObject, info.lifeTime);
        Invoke("DelayDestroy", info.lifeTime);
    }

    void Update()
    {
        //  所有子弹都是朝自己面朝向运动
        transform.Translate(Vector3.forward * info.forwardSpeed * Time.deltaTime);
        //  1直线,不需要额外处理
        //  2曲线,sin类曲线
        //  3右抛物线
        //  4左抛物线
        //  5跟踪线
        switch (info.type)
        {
            case 2:
                time += Time.deltaTime;
                //  这里用roundSpeed控制极点间的速度,因为这种方式用不上这个速度
                transform.Translate(Vector3.right *  info.rightSpeed * Time.deltaTime * Mathf.Sin(time * info.roundSpeed));
                break;
            case 3:
                //  这是用一直旋转来达到曲线运动
                transform.rotation *= Quaternion.AngleAxis(info.roundSpeed * Time.deltaTime, Vector3.up);
                break;
            case 4:
                transform.rotation *= Quaternion.AngleAxis(-info.roundSpeed * Time.deltaTime, Vector3.up);
                break;
            case 5:
                //  这个四元数方法有点忘了
                transform.rotation = Quaternion.Slerp(transform.rotation,
                                              Quaternion.LookRotation(PlayerObject.Instance.transform.position - transform.position),
                                              info.roundSpeed * Time.deltaTime);
                break;
        }
    }

    public void DelayDestroy()
    {
        Dead();
    }

    //  销毁子弹
    public void Dead()
    {
        //  创建死亡特效
        GameObject effObj = Instantiate(Resources.Load<GameObject>(info.deadEffRes));
        effObj.transform.position = transform.position;
        //  销毁子弹对象
        Destroy(gameObject);
        //  移除特效
        Destroy(effObj, 0.5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        PlayerObject player = other.GetComponent<PlayerObject>();
        player.Wound();
        Dead();
    }
}
