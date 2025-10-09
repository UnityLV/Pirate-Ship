using System;
using UnityEngine;
using UnityEngine.UI;

public class PagesButtonSwitcher : MonoBehaviour
{
    public Page[] pages;

    private void Awake()
    {
        foreach (var page in pages)
        {
            page.PageButton.onClick.AddListener(() =>
            {
                foreach (var p in pages)
                {
                    p.PageObject.SetActive(p == page);
                }
            });
        }
    }

    private void OnEnable()
    {
        foreach (var p in pages)
        {
            p.PageObject.SetActive(p ==  pages[0]);
        }
    }

    [Serializable]
    public class Page
    {
        public Button PageButton;
        public GameObject PageObject;
    }
}