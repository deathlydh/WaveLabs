using System;
using System.Collections.Generic;

namespace WaveProject.Services
{
	public static class ServiceManager
	{
		private static readonly Dictionary<Type, IService> Services;

		public static bool TryAddService(IService service)
		{
			return default;
		}

		public static bool TryGetService<T>(out T service) where T : IService
		{
			service = default;
			return default;
		}

		public static void ClearServices()
		{
		}
	}
}
