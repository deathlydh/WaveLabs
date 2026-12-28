using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace WaveProject.Services
{
	[Token(Token = "0x200005C")]
	public static class ServiceManager
	{
		[Token(Token = "0x40001FD")]
		[FieldOffset(Offset = "0x0")]
		private static readonly Dictionary<Type, IService> Services;

		[Token(Token = "0x6000254")]
		[Address(RVA = "0xAFA0", Offset = "0xAFA0", VA = "0xAFA0")]
		public static bool TryAddService(IService service)
		{
			return default;
		}

		[Token(Token = "0x6000255")]
		public static bool TryGetService<T>(out T service) where T : IService
		{
			return default;
		}

		[Token(Token = "0x6000256")]
		[Address(RVA = "0xAFB6", Offset = "0xAFB6", VA = "0xAFB6")]
		public static void ClearServices()
		{
		}
	}
}
