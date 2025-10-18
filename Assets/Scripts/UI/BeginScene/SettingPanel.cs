using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingPanel : BasePanel<SettingPanel>
{
    public UIButton btnClose;
    public UISlider sliderMusic;
    public UISlider sliderSound;
    public UIToggle toggleMusic;
    public UIToggle toggleSound;

    public override void Init()
    {
        //  关闭
        btnClose.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
        }));

        //  音乐拖动条
        sliderMusic.onChange.Add(new EventDelegate(() =>
        {
            DataMgr.Instance.SetMusicValue(sliderMusic.value);
        }));

        //  音效拖动条
        sliderSound.onChange.Add(new EventDelegate(() =>
        {
            DataMgr.Instance.SetSoundValue(sliderSound.value);
        }));

        //  音乐开关
        toggleMusic.onChange.Add(new EventDelegate(() =>
        {
            DataMgr.Instance.SetMusicIsOpen(toggleMusic.value);
        }));

        //  音效开关
        toggleSound.onChange.Add(new EventDelegate(() =>
        {
            DataMgr.Instance.SetSoundIsOpen(toggleSound.value);
        }));

        HideMe();
    }

    public override void HideMe()
    {
        base.HideMe();
        //  隐藏时保存数据
        DataMgr.Instance.SaveMusicData();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //  打开时获取存储的数据
        MusicData data = DataMgr.Instance.musicData;
        sliderMusic.value = data.musicValue;
        sliderSound.value = data.soundValue;
        toggleMusic.value = data.musicIsOpen;
        toggleSound.value = data.soundIsOpen;
    }
}
