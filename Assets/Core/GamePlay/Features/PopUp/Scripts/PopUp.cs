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

    public void Show(PopUpRequestData requestData)
    {
        titleText.text = requestData.Title;
        descriptionText.text = requestData.Description;
        acceptButton.GetComponentInChildren<TMP_Text>().text = requestData.AcceptButtonText;
        acceptButton.onClick.RemoveAllListeners();
        acceptButton.onClick.AddListener(() =>
        {
            requestData.AcceptAction?.Invoke();
            gameObject.SetActive(false);
        });

        if (string.IsNullOrEmpty(requestData.DeclineButtonText))
        {
            declineButton.gameObject.SetActive(false);
        }
        else
        {
            declineButton.gameObject.SetActive(true);
            declineButton.GetComponentInChildren<TMP_Text>().text = requestData.DeclineButtonText;
            declineButton.onClick.RemoveAllListeners();
            declineButton.onClick.AddListener(() =>
            {
                requestData.DeclineAction?.Invoke();
                gameObject.SetActive(false);
            });
        }

        gameObject.SetActive(true);
    }

    public struct PopUpRequestData
    {
        public string Title;
        public string Description;
        public string AcceptButtonText;
        public string? DeclineButtonText;
        public Action? AcceptAction;
        public Action? DeclineAction;

        public PopUpRequestData(
            string description,
            string title = "Ahoy!",
            string acceptButtonText = "Ok", 
            string declineButtonText = null, 
            Action? acceptAction = null,
            Action? declineAction = null)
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