using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000002")]
public static class DebugExtension
{
	[Token(Token = "0x6000001")]
	[Address(RVA = "0xAF69", Offset = "0xAF69", VA = "0xAF69")]
	public static void DebugPoint(Vector3 position, Color color, float scale = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0xB01C", Offset = "0xB01C", VA = "0xB01C")]
	public static void DebugPoint(Vector3 position, float scale = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0xAF6A", Offset = "0xAF6A", VA = "0xAF6A")]
	public static void DebugBounds(Bounds bounds, Color color, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0xB01D", Offset = "0xB01D", VA = "0xB01D")]
	public static void DebugBounds(Bounds bounds, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0xAF6B", Offset = "0xAF6B", VA = "0xAF6B")]
	public static void DebugLocalCube(Transform transform, Vector3 size, Color color, [Optional] Vector3 center, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0xB01E", Offset = "0xB01E", VA = "0xB01E")]
	public static void DebugLocalCube(Transform transform, Vector3 size, [Optional] Vector3 center, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0xAF6C", Offset = "0xAF6C", VA = "0xAF6C")]
	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, Color color, [Optional] Vector3 center, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0xB01F", Offset = "0xB01F", VA = "0xB01F")]
	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, [Optional] Vector3 center, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0xAF6D", Offset = "0xAF6D", VA = "0xAF6D")]
	public static void DebugCircle(Vector3 position, Vector3 up, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0xB020", Offset = "0xB020", VA = "0xB020")]
	public static void DebugCircle(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0xB021", Offset = "0xB021", VA = "0xB021")]
	public static void DebugCircle(Vector3 position, Vector3 up, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0xB022", Offset = "0xB022", VA = "0xB022")]
	public static void DebugCircle(Vector3 position, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0xAF6E", Offset = "0xAF6E", VA = "0xAF6E")]
	public static void DebugWireSphere(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0xB023", Offset = "0xB023", VA = "0xB023")]
	public static void DebugWireSphere(Vector3 position, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0xAF6F", Offset = "0xAF6F", VA = "0xAF6F")]
	public static void DebugCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0xB024", Offset = "0xB024", VA = "0xB024")]
	public static void DebugCylinder(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0xAF71", Offset = "0xAF71", VA = "0xAF71")]
	public static void DebugCone(Vector3 position, Vector3 direction, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0xB025", Offset = "0xB025", VA = "0xB025")]
	public static void DebugCone(Vector3 position, Vector3 direction, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0xB026", Offset = "0xB026", VA = "0xB026")]
	public static void DebugCone(Vector3 position, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0xB027", Offset = "0xB027", VA = "0xB027")]
	public static void DebugCone(Vector3 position, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0xAF72", Offset = "0xAF72", VA = "0xAF72")]
	public static void DebugArrow(Vector3 position, Vector3 direction, Color color, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0xB028", Offset = "0xB028", VA = "0xB028")]
	public static void DebugArrow(Vector3 position, Vector3 direction, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0xAF73", Offset = "0xAF73", VA = "0xAF73")]
	public static void DebugCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0xB029", Offset = "0xB029", VA = "0xB029")]
	public static void DebugCapsule(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0xAF75", Offset = "0xAF75", VA = "0xAF75")]
	public static void DrawPoint(Vector3 position, Color color, float scale = 1f)
	{
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0xB02A", Offset = "0xB02A", VA = "0xB02A")]
	public static void DrawPoint(Vector3 position, float scale = 1f)
	{
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0xAF76", Offset = "0xAF76", VA = "0xAF76")]
	public static void DrawBounds(Bounds bounds, Color color)
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0xB02B", Offset = "0xB02B", VA = "0xB02B")]
	public static void DrawBounds(Bounds bounds)
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0xAF77", Offset = "0xAF77", VA = "0xAF77")]
	public static void DrawLocalCube(Transform transform, Vector3 size, Color color, [Optional] Vector3 center)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0xB02C", Offset = "0xB02C", VA = "0xB02C")]
	public static void DrawLocalCube(Transform transform, Vector3 size, [Optional] Vector3 center)
	{
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0xAF78", Offset = "0xAF78", VA = "0xAF78")]
	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, Color color, [Optional] Vector3 center)
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0xB02D", Offset = "0xB02D", VA = "0xB02D")]
	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, [Optional] Vector3 center)
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0xAF79", Offset = "0xAF79", VA = "0xAF79")]
	public static void DrawCircle(Vector3 position, Vector3 up, Color color, float radius = 1f)
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0xB02E", Offset = "0xB02E", VA = "0xB02E")]
	public static void DrawCircle(Vector3 position, Color color, float radius = 1f)
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0xB02F", Offset = "0xB02F", VA = "0xB02F")]
	public static void DrawCircle(Vector3 position, Vector3 up, float radius = 1f)
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0xB030", Offset = "0xB030", VA = "0xB030")]
	public static void DrawCircle(Vector3 position, float radius = 1f)
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0xAF7A", Offset = "0xAF7A", VA = "0xAF7A")]
	public static void DrawCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0xB031", Offset = "0xB031", VA = "0xB031")]
	public static void DrawCylinder(Vector3 start, Vector3 end, float radius = 1f)
	{
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0xAF7B", Offset = "0xAF7B", VA = "0xAF7B")]
	public static void DrawCone(Vector3 position, Vector3 direction, Color color, float angle = 45f)
	{
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0xB032", Offset = "0xB032", VA = "0xB032")]
	public static void DrawCone(Vector3 position, Vector3 direction, float angle = 45f)
	{
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0xB033", Offset = "0xB033", VA = "0xB033")]
	public static void DrawCone(Vector3 position, Color color, float angle = 45f)
	{
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0xB034", Offset = "0xB034", VA = "0xB034")]
	public static void DrawCone(Vector3 position, float angle = 45f)
	{
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0xAF7C", Offset = "0xAF7C", VA = "0xAF7C")]
	public static void DrawArrow(Vector3 position, Vector3 direction, Color color)
	{
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0xB035", Offset = "0xB035", VA = "0xB035")]
	public static void DrawArrow(Vector3 position, Vector3 direction)
	{
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0xAF7D", Offset = "0xAF7D", VA = "0xAF7D")]
	public static void DrawCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0xB036", Offset = "0xB036", VA = "0xB036")]
	public static void DrawCapsule(Vector3 start, Vector3 end, float radius = 1f)
	{
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0xB037", Offset = "0xB037", VA = "0xB037")]
	public static string MethodsOfObject(object obj, bool includeInfo = false)
	{
		return null;
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0xB038", Offset = "0xB038", VA = "0xB038")]
	public static string MethodsOfType(Type type, bool includeInfo = false)
	{
		return null;
	}
}
