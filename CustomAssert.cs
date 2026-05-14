using System;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000012 RID: 18
public static class CustomAssert
{
	// Token: 0x06000067 RID: 103 RVA: 0x00003728 File Offset: 0x00001928
	private static string WithExpectedActual(string message, object expected, object actual)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message + "\n" + string.Format("Expected: {0}\nActual: {1}", expected, actual);
		}
		return string.Format("Expected: {0}\nActual: {1}", expected, actual);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00003758 File Offset: 0x00001958
	private static void Fail(string details, string context)
	{
		if (Assert.raiseExceptions)
		{
			throw new AssertionException(details, context);
		}
		if (details == null)
		{
			details = "Assertion has failed";
		}
		if (context != null)
		{
			details = context + "\n" + details;
		}
		Debug.LogAssertion(details);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0000378C File Offset: 0x0000198C
	public static void That(bool condition, string message = null)
	{
		if (!condition)
		{
			global::CustomAssert.Fail("Assertion has failed", message);
		}
	}

	// Token: 0x0600006A RID: 106 RVA: 0x0000379C File Offset: 0x0000199C
	public static void IsGreater(float actual, float expected, string message = null)
	{
		if (actual <= expected)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(null, string.Format("> {0}", expected), actual), message);
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x000037C4 File Offset: 0x000019C4
	public static void IsGreaterOrEqual(float actual, float expected, string message = null)
	{
		if (actual < expected)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(null, string.Format(">= {0}", expected), actual), message);
		}
	}

	// Token: 0x0600006C RID: 108 RVA: 0x000037EC File Offset: 0x000019EC
	public static void IsLess(float actual, float expected, string message = null)
	{
		if (actual >= expected)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(null, string.Format("< {0}", expected), actual), message);
		}
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00003814 File Offset: 0x00001A14
	public static void IsLessOrEqual(float actual, float expected, string message = null)
	{
		if (actual > expected)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(null, string.Format("<= {0}", expected), actual), message);
		}
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0000383C File Offset: 0x00001A3C
	public static void IsOn(global::BaseEntity entity, string message = null)
	{
		bool flag = entity.IsOn();
		if (!flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " On flag mismatch", true, flag), message);
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0000387C File Offset: 0x00001A7C
	public static void IsOff(global::BaseEntity entity, string message = null)
	{
		bool flag = entity.IsOn();
		if (flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " On flag mismatch", false, flag), message);
		}
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000038BC File Offset: 0x00001ABC
	public static void IsBusy(global::BaseEntity entity, string message = null)
	{
		bool flag = entity.IsBusy();
		if (!flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " Busy flag mismatch", true, flag), message);
		}
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000038FC File Offset: 0x00001AFC
	public static void HasPower(global::IOEntity entity, string message = null)
	{
		bool flag = entity.HasFlag(global::BaseEntity.Flags.Reserved8);
		if (!flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " HasPower flag mismatch", true, flag), message);
		}
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00003940 File Offset: 0x00001B40
	public static void HasNoPower(global::IOEntity entity, string message = null)
	{
		bool flag = entity.HasFlag(global::BaseEntity.Flags.Reserved8);
		if (flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " HasPower flag mismatch", false, flag), message);
		}
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00003984 File Offset: 0x00001B84
	public static void IsOpen(global::BaseEntity entity, string message = null)
	{
		bool flag = entity.IsOpen();
		if (!flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " Open flag mismatch", true, flag), message);
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000039C4 File Offset: 0x00001BC4
	public static void IsClosed(global::BaseEntity entity, string message = null)
	{
		bool flag = entity.IsOpen();
		if (flag)
		{
			global::CustomAssert.Fail(global::CustomAssert.WithExpectedActual(entity.name + " Open flag mismatch", false, flag), message);
		}
	}
}
