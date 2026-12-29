using System.IO;
using TMPro;
using UnityEngine;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject.Room
{
	public class BlackboardController : MonoBehaviour
	{
		[SerializeField]
		private TMP_InputField _boardText;

		private InputController _inputController;

		private void OnEnable()
		{
			if (_boardText != null)
			{
				_boardText.onSelect.AddListener(OnTextSelected);
				_boardText.onDeselect.AddListener(OnTextDeselected);
			}
		}

		private void OnDisable()
		{
			if (_boardText != null)
			{
				_boardText.onSelect.RemoveListener(OnTextSelected);
				_boardText.onDeselect.RemoveListener(OnTextDeselected);
			}
		}

		private void Start()
		{
			ServiceManager.TryGetService(out _inputController);
			LoadText();
		}

		private void LoadText()
		{
			string text = ReadString();
			if (!string.IsNullOrEmpty(text))
			{
				_boardText.text = text;
			}
		}

		private void OnTextSelected(string _)
		{
			_inputController?.BlockMovement(true);
		}

		private void OnTextDeselected(string _)
		{
			_inputController?.BlockMovement(false);
		}

		private static string ReadString()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return string.Empty;
#else
			string basePath = Application.streamingAssetsPath;
			if (string.IsNullOrEmpty(basePath) || basePath.Contains("://"))
			{
				return string.Empty;
			}

			try
			{
				string path = Path.Combine(basePath, "description.txt");
				if (!File.Exists(path))
				{
					return string.Empty;
				}

				using (StreamReader reader = new StreamReader(path))
				{
					return reader.ReadToEnd();
				}
			}
			catch (System.Exception)
			{
				return string.Empty;
			}
#endif
		}
	}
}
