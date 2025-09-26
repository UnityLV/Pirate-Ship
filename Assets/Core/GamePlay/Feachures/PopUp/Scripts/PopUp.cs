using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#pragma warning disable CS8601
public class PopUp : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Button acceptButton;
    public Button declineButton;

    public void Show(PopUpData data)
    {
        titleText.text = data.Title;
        descriptionText.text = data.Description;
        acceptButton.GetComponentInChildren<TMP_Text>().text = data.AcceptButtonText;
        acceptButton.onClick.RemoveAllListeners();
        acceptButton.onClick.AddListener(() =>
        {
            data.AcceptAction?.Invoke();
            gameObject.SetActive(false);
        });

        if (string.IsNullOrEmpty(data.DeclineButtonText))
        {
            declineButton.gameObject.SetActive(false);
        }
        else
        {
            declineButton.gameObject.SetActive(true);
            declineButton.GetComponentInChildren<TMP_Text>().text = data.DeclineButtonText;
            declineButton.onClick.RemoveAllListeners();
            declineButton.onClick.AddListener(() =>
            {
                data.DeclineAction?.Invoke();
                gameObject.SetActive(false);
            });
        }

        gameObject.SetActive(true);
    }

    public struct PopUpData
    {
        public string Title;
        public string Description;
        public string AcceptButtonText;
        public string DeclineButtonText;
        public Action? AcceptAction;
        public Action? DeclineAction;

        public PopUpData(string description, string title = "Ahoy!", string acceptButtonText = "Ok", string declineButtonText = null, Action? acceptAction = null, Action declineAction = null)
        {
            Title = title;
            Description = description;
            AcceptButtonText = acceptButtonText;
            DeclineButtonText = declineButtonText;
            AcceptAction = acceptAction;
            DeclineAction = declineAction;
        }
    }
}