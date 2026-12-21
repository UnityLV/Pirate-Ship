using System;
using Core.GamePlay.Features.Tools.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// reusable 1- or 2-button modal dialog configured from PopUpRequestData
/// </summary>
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
            this.Disable();
        });

        if (string.IsNullOrEmpty(requestData.DeclineButtonText))
        {
            declineButton.Disable();
        }
        else
        {
            declineButton.Enable();
            declineButton.GetComponentInChildren<TMP_Text>().text = requestData.DeclineButtonText;
            declineButton.onClick.RemoveAllListeners();
            declineButton.onClick.AddListener(() =>
            {
                requestData.DeclineAction?.Invoke();
                this.Disable();
            });
        }

        this.Enable();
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