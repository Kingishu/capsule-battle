using System;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour 
{
	public GameObject menu;
	public GameObject optionsMenu;

	public Slider[] sliders;
	public Toggle[] toggles;
	public Toggle fullScreenToggle;

	public int[] screenWidth;

	private int activeScreenIndex;
	

	private void Start()
	{
		activeScreenIndex = PlayerPrefs.GetInt("activeScreenIndex");
		bool isFullScreen = PlayerPrefs.GetInt("fullscreen")==1?true:false;
		
		sliders [0].value = AudioManager.instance.masterVolumePercent;
		sliders [1].value = AudioManager.instance.musicVolumePercent;
		sliders [2].value = AudioManager.instance.sfxVolumePercent;
		
		for (int i = 0; i < toggles.Length; i++) {
			toggles [i].isOn = i == activeScreenIndex;
		}
		
		fullScreenToggle.isOn = isFullScreen;
		SetFullScreen(fullScreenToggle.isOn);
	}

	public void Play()
	{
		SceneManager.LoadScene("Game");
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void OptionsMenu()
	{
		menu.SetActive(false);
		optionsMenu.SetActive(true);
	}

	public void MainMenu()
	{
		menu.SetActive(true);
		optionsMenu.SetActive(false);
	}

	public void SetScreenResolution(int index)
	{
		if (toggles[index].isOn)
		{
			activeScreenIndex=index;
			float aspect = 16 / 9f;
			Screen.SetResolution(screenWidth[index], (int)(screenWidth[index]/aspect), false);
			PlayerPrefs.SetInt("activeScreenIndex",activeScreenIndex);
			PlayerPrefs.Save();
		}
	}

	public void SetFullScreen(bool isFullScreen)
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].interactable=!isFullScreen;
		}

		if (isFullScreen)
		{
			Resolution[] resolutions = Screen.resolutions;
			Resolution maxResolution = resolutions[resolutions.Length-1];
			Screen.SetResolution(maxResolution.width, maxResolution.height,true);
		}
		else
		{
			SetScreenResolution(activeScreenIndex);
		}
		PlayerPrefs.SetInt ("fullscreen", ((isFullScreen) ? 1 : 0));
		PlayerPrefs.Save ();
	}

	public void SetMasterVolume(float value) {
		AudioManager.instance.SetVolume (value, AudioManager.AudioChannel.Master);
	}

	public void SetMusicVolume(float value) {
		AudioManager.instance.SetVolume (value, AudioManager.AudioChannel.Music);
	}

	public void SetSfxVolume(float value) {
		AudioManager.instance.SetVolume (value, AudioManager.AudioChannel.Sfx);
	}
}