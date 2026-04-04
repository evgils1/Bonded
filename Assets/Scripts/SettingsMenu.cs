using System.Drawing;
using UnityEngine;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer masterMixer;
    public AudioMixer musicMixer;
    public AudioMixer sfxMixer;
    public void SetVolumeMaster(float volume)
    {
        masterMixer.SetFloat("Volume", volume);
    }

    public void SetVolumeMusic(float volume)
    {
        musicMixer.SetFloat("Music", volume);
    }

    public void SetVolumeSFX(float volume)
    {
        sfxMixer.SetFloat("SFX", volume);
    }

    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }
}
