using UnityEngine;

namespace WaveProject.Extensions
{
	public static class MonoExtensions
	{
		public static T Get<T>(this MonoBehaviour mono) where T : MonoBehaviour
		{
			GameObject gameObject = new GameObject();
			gameObject.name = typeof(T).Name;
			return gameObject.AddComponent<T>();
		}
	}
}
