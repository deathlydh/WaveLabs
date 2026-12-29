using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI
{
	/// <summary>
	/// Handles the Escape key consistently across MainMenu and Lab1-Lab4 scenes,
	/// closing the topmost active overlay first (Guide -> Help -> Menu -> Lab Modal -> Home Menu).
	/// </summary>
	public class LabEscKeyHandler : MonoBehaviour
	{
		[SerializeField]
		private EquipmentGuideUIView _guideView = null;

		[SerializeField]
		private HelpUIView _helpView = null;

		[SerializeField]
		private MenuUIView _menuView = null;

		[SerializeField]
		private GameObject _labModalRoot = null;

		[SerializeField]
		private Button _labModalCancelButton = null;

		[SerializeField]
		private MainMenu _mainMenu = null;

		[SerializeField]
		private Transform _mainMenuHomePanel = null;

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				HandleEscape();
			}
		}

		/// <summary>
		/// Closes the highest-priority open overlay. Returns true if an overlay was closed.
		/// </summary>
		public bool HandleEscape()
		{
			if (_guideView != null && _guideView.IsOpen)
			{
				_guideView.Close();
				return true;
			}

			if (_helpView != null && _helpView.IsOpened)
			{
				_helpView.CloseIfOpen();
				return true;
			}

			if (_menuView != null && _menuView.IsOpened)
			{
				_menuView.CloseIfOpen();
				return true;
			}

			if (_labModalRoot != null && _labModalRoot.activeInHierarchy &&
				_labModalCancelButton != null && _labModalCancelButton.gameObject.activeInHierarchy && _labModalCancelButton.interactable)
			{
				_labModalCancelButton.onClick.Invoke();
				return true;
			}

			if (_mainMenu != null && _mainMenuHomePanel != null && !_mainMenuHomePanel.gameObject.activeSelf)
			{
				_mainMenu.SetActiveMenu(_mainMenuHomePanel);
				return true;
			}

			return false;
		}
	}
}
