using System;
using System.Diagnostics;
using UnityEngine;

namespace Rust.Assertions
{
	// Token: 0x020017F5 RID: 6133
	public static class Assert
	{
		// Token: 0x06008E91 RID: 36497 RVA: 0x0032ADF0 File Offset: 0x00328FF0
		public static void That(bool condition, string message = "Assertion failed")
		{
			if (!condition)
			{
				UnityEngine.Debug.LogError(message);
			}
		}

		// Token: 0x06008E92 RID: 36498 RVA: 0x0032ADFC File Offset: 0x00328FFC
		[Conditional("SERVER")]
		public static void ThatOnServer(bool condition, string message = "Server assertion failed")
		{
			if (!condition)
			{
				UnityEngine.Debug.LogError(message);
			}
		}

		// Token: 0x06008E93 RID: 36499 RVA: 0x0032AE08 File Offset: 0x00329008
		[Conditional("CLIENT")]
		public static void ThatOnClient(bool condition, string message = "Client assertion failed")
		{
			if (!condition)
			{
				UnityEngine.Debug.LogError(message);
			}
		}

		// Token: 0x06008E94 RID: 36500 RVA: 0x0032AE14 File Offset: 0x00329014
		public static void NotNull(object obj, string message = "Value must not be null")
		{
			Assert.That(obj != null, message);
		}

		// Token: 0x06008E95 RID: 36501 RVA: 0x0032AE20 File Offset: 0x00329020
		public static void Equal(object actual, object expected, string message = "Values are not equal")
		{
			Assert.That(Assert.AreEqual(actual, expected), message);
		}

		// Token: 0x06008E96 RID: 36502 RVA: 0x0032AE30 File Offset: 0x00329030
		public static void NotEqual(object actual, object notExpected, string message = "Values should not be equal")
		{
			Assert.That(!Assert.AreEqual(actual, notExpected), message);
		}

		// Token: 0x06008E97 RID: 36503 RVA: 0x0032AE44 File Offset: 0x00329044
		public static void InRange<T>(T value, T min, T max, string message = "Values not in range") where T : IComparable<T>
		{
			Assert.That(value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0, message);
		}

		// Token: 0x06008E98 RID: 36504 RVA: 0x0032AE74 File Offset: 0x00329074
		private static bool AreEqual(object a, object b)
		{
			if (a is UnityEngine.Object || b is UnityEngine.Object)
			{
				return (UnityEngine.Object)a == (UnityEngine.Object)b;
			}
			return object.Equals(a, b);
		}

		// Token: 0x06008E99 RID: 36505 RVA: 0x0032AEA0 File Offset: 0x003290A0
		public static void EntityValid(global::BaseEntity entity)
		{
			if (!entity)
			{
				throw new Assert.NullEntityException();
			}
			if (!entity.IsValid())
			{
				throw new Assert.InvalidEntityException();
			}
		}

		// Token: 0x06008E9A RID: 36506 RVA: 0x0032AEC0 File Offset: 0x003290C0
		public static void EntityIsServer(global::BaseEntity entity)
		{
			Assert.EntityValid(entity);
			if (!entity.isServer)
			{
				throw new Assert.WrongSideException("server");
			}
		}

		// Token: 0x06008E9B RID: 36507 RVA: 0x0032AEDC File Offset: 0x003290DC
		public static void EntityIsClient(global::BaseEntity entity)
		{
			Assert.EntityValid(entity);
			if (entity.isServer)
			{
				throw new Assert.WrongSideException("client");
			}
		}

		// Token: 0x06008E9C RID: 36508 RVA: 0x0032AEF8 File Offset: 0x003290F8
		public static void RefValid<T>(global::ResourceRef<T> gRef) where T : UnityEngine.Object
		{
			if (gRef == null)
			{
				throw new Assert.NullResourceRefException();
			}
			if (!gRef.isValid)
			{
				throw new Assert.InvalidResourceRefException();
			}
		}

		// Token: 0x020017F6 RID: 6134
		public class SafetyException : Exception
		{
			// Token: 0x06008E9D RID: 36509 RVA: 0x0032AF14 File Offset: 0x00329114
			public SafetyException(string message) : base(message)
			{
			}
		}

		// Token: 0x020017F7 RID: 6135
		public class NullEntityException : Assert.SafetyException
		{
			// Token: 0x06008E9E RID: 36510 RVA: 0x0032AF20 File Offset: 0x00329120
			public NullEntityException() : base("Entity reference is null.")
			{
			}
		}

		// Token: 0x020017F8 RID: 6136
		public class InvalidEntityException : Assert.SafetyException
		{
			// Token: 0x06008E9F RID: 36511 RVA: 0x0032AF30 File Offset: 0x00329130
			public InvalidEntityException() : base("Entity is invalid.")
			{
			}
		}

		// Token: 0x020017F9 RID: 6137
		public class WrongSideException : Assert.SafetyException
		{
			// Token: 0x06008EA0 RID: 36512 RVA: 0x0032AF40 File Offset: 0x00329140
			public WrongSideException(string side) : base("Entity is not a " + side + "-side entity.")
			{
			}
		}

		// Token: 0x020017FA RID: 6138
		public class NullResourceRefException : Assert.SafetyException
		{
			// Token: 0x06008EA1 RID: 36513 RVA: 0x0032AF58 File Offset: 0x00329158
			public NullResourceRefException() : base("ResourceRef is null.")
			{
			}
		}

		// Token: 0x020017FB RID: 6139
		public class InvalidResourceRefException : Assert.SafetyException
		{
			// Token: 0x06008EA2 RID: 36514 RVA: 0x0032AF68 File Offset: 0x00329168
			public InvalidResourceRefException() : base("ResourceRef is invalid.")
			{
			}
		}
	}
}
