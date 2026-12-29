using System;
using System.Collections.Generic;
using UnityEngine;

namespace WaveProject.Services
{
	public static class ServiceManager
	{
		private static readonly Dictionary<Type, IService> Services = new Dictionary<Type, IService>();

		public static bool TryAddService(IService service)
		{
			bool result = Services.TryAdd(service.GetType(), service);
			if (!result)
			{
				string message = string.Empty;
				_ = Services[service.GetType()];
				if (service is MonoBehaviour monoBehaviour)
				{
					message = "Current service was deleted";
					UnityEngine.Object.Destroy(monoBehaviour.gameObject);
				}

				Debug.Log(string.Format("Error, the service {0} already exists! {1}", service.GetType(), message));
			}

			Debug.Log("Services count: " + Services.Count);
			return result;
		}

		public static bool TryGetService<T>(out T service) where T : IService
		{
			if (Services.TryGetValue(typeof(T), out IService existingService))
			{
				service = (T)existingService;
				return true;
			}

			service = default;
			Debug.Log(string.Format("Service - {0} not created yet", typeof(T)));
			return false;
		}

		public static void ClearServices()
		{
			Services.Clear();
		}
	}
}
