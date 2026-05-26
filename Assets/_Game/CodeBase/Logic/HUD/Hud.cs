using System;
using CodeBase.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Logic.HUD
{
    public class Hud : MonoBehaviour
    {
        public event Action UndoClicked;
        
        [SerializeField] private Button _undoButton;
        [SerializeField] private TMP_Text _statusText;

        public RectTransform CanvasRoot => (RectTransform)transform;

        public void Construct()
        {
            _undoButton.onClick.AddListener(OnUndoClick);
            SetUndoInteractable(false);
            SetStatus("Select a stack, then tap another stack to move the top card.");
        }

        private void OnDestroy()
        {
            _undoButton.onClick.RemoveListener(OnUndoClick);
        }

        public void SetUndoInteractable(bool interactable)
        {
            if (_undoButton != null)
            {
                _undoButton.interactable = interactable;
            }
        }

        public void SetStatus(string status)
        {
            if (_statusText != null)
            {
                _statusText.text = status;
            }
        }

        private void OnUndoClick()
        {
            UndoClicked.TryToCall();
        }
    }
}
