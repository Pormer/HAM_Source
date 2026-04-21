using System;
using Ami.BroAudio;
using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public class SettingViewUI : MonoBehaviour
    {
        [SerializeField] private InputReaderSO inputReader;
        [SerializeField] private GameEventChannelSO sceneChannel;
        [SerializeField] private GameEventChannelSO npcChannel;
        [SerializeField] private Image settingPanel;

        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;

        [SerializeField] private Transform endPointTrm;

        private float _startYPos;
        private bool _canPopUp;
        private bool _isToggleActive;
        private bool _isPanelMoving;

        private void Awake()
        {
            inputReader.OnCancelPressed += HandleCancelPressed;
            npcChannel.AddListener<OpenStorePopupEvent>(HandleOpenStorePopupEvent);
            npcChannel.AddListener<OpenUpgradePopupEvent>(HandleOpenUpgradePopupEvent);
            npcChannel.AddListener<ClosePopupEvent>(HandleClosePopupEvent);

            bgmVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            OnBgmVolumeChanged(bgmVolumeSlider.value);
            sfxVolumeSlider.value = PlayerPrefs.GetFloat("SfxVolume", 1f);
            OnSfxVolumeChanged(sfxVolumeSlider.value);

            _startYPos = settingPanel.transform.position.y;

            settingPanel.gameObject.SetActive(false);

            _canPopUp = true;
            _isToggleActive = true;
            _isPanelMoving = false;
        }

        private void OnDestroy()
        {
            inputReader.OnCancelPressed -= HandleCancelPressed;
            npcChannel.RemoveListener<OpenStorePopupEvent>(HandleOpenStorePopupEvent);
            npcChannel.RemoveListener<OpenUpgradePopupEvent>(HandleOpenUpgradePopupEvent);
            npcChannel.RemoveListener<ClosePopupEvent>(HandleClosePopupEvent);
        }

        public void HandleCancelPressed()
        {
            if (!_canPopUp || _isPanelMoving) return;
            ActiveSettingView(_isToggleActive);
        }

        public void ActiveSettingView(bool isActive)
        {
            _isPanelMoving = true;

            if (isActive)
            {
                settingPanel.gameObject.SetActive(true);

                Time.timeScale = 0;
                inputReader.EnablePlayerInput(false);

                settingPanel.transform.DOMoveY(endPointTrm.position.y, 0.5f).SetEase(Ease.OutCubic).SetUpdate(true)
                    .OnComplete(() => _isPanelMoving = false);
            }
            else
            {
                settingPanel.transform.DOMoveY(_startYPos, 0.5f).SetEase(Ease.OutCubic).SetUpdate(true)
                    .OnComplete((() =>
                    {
                        settingPanel.gameObject.SetActive(false);
                        _isPanelMoving = false;
                    }));
                inputReader.EnablePlayerInput(true);
                Time.timeScale = 1;
            }

            _isToggleActive = !isActive;
        }

        public void OnBgmVolumeChanged(float value)
        {
            BroAudio.SetVolume(BroAudioType.Music, value);
            PlayerPrefs.SetFloat("MusicVolume", value);
        }

        public void OnSfxVolumeChanged(float value)
        {
            BroAudio.SetVolume(BroAudioType.SFX, value);
            PlayerPrefs.SetFloat("SfxVolume", value);
        }

        public void OnGotoTitle()
        {
            var evt = SceneEvents.SceneLoadEvent;
            evt.sceneName = "Title";
            sceneChannel.RaiseEvent(evt);
        }

        private void OpenPopupEvent()
        {
            _canPopUp = false;
        }

        private void HandleOpenUpgradePopupEvent(OpenUpgradePopupEvent evt)
        {
            OpenPopupEvent();
        }

        private void HandleOpenStorePopupEvent(OpenStorePopupEvent evt)
        {
            OpenPopupEvent();
        }

        private void HandleClosePopupEvent(ClosePopupEvent evt)
        {
            _canPopUp = true;
        }
    }
}