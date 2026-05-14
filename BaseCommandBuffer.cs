using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200123D RID: 4669
public class BaseCommandBuffer : MonoBehaviour
{
	// Token: 0x06006E18 RID: 28184 RVA: 0x00273784 File Offset: 0x00271984
	protected CommandBuffer GetCommandBuffer(string name, Camera camera, CameraEvent cameraEvent)
	{
		Dictionary<int, CommandBuffer> dictionary;
		if (!this.cameras.TryGetValue(camera, out dictionary))
		{
			dictionary = new Dictionary<int, CommandBuffer>();
			this.cameras.Add(camera, dictionary);
		}
		CommandBuffer commandBuffer;
		if (dictionary.TryGetValue((int)cameraEvent, out commandBuffer))
		{
			commandBuffer.Clear();
		}
		else
		{
			commandBuffer = new CommandBuffer();
			commandBuffer.name = name;
			dictionary.Add((int)cameraEvent, commandBuffer);
			this.CleanupCamera(name, camera, cameraEvent);
			camera.AddCommandBuffer(cameraEvent, commandBuffer);
		}
		return commandBuffer;
	}

	// Token: 0x06006E19 RID: 28185 RVA: 0x002737F0 File Offset: 0x002719F0
	protected void CleanupCamera(string name, Camera camera, CameraEvent cameraEvent)
	{
		foreach (CommandBuffer commandBuffer in camera.GetCommandBuffers(cameraEvent))
		{
			if (commandBuffer.name == name)
			{
				camera.RemoveCommandBuffer(cameraEvent, commandBuffer);
			}
		}
	}

	// Token: 0x06006E1A RID: 28186 RVA: 0x00273830 File Offset: 0x00271A30
	protected void CleanupCommandBuffer(Camera camera, CameraEvent cameraEvent)
	{
		Dictionary<int, CommandBuffer> dictionary;
		if (!this.cameras.TryGetValue(camera, out dictionary))
		{
			return;
		}
		CommandBuffer buffer;
		if (!dictionary.TryGetValue((int)cameraEvent, out buffer))
		{
			return;
		}
		camera.RemoveCommandBuffer(cameraEvent, buffer);
	}

	// Token: 0x06006E1B RID: 28187 RVA: 0x00273864 File Offset: 0x00271A64
	protected void Cleanup()
	{
		foreach (KeyValuePair<Camera, Dictionary<int, CommandBuffer>> keyValuePair in this.cameras)
		{
			Camera key = keyValuePair.Key;
			Dictionary<int, CommandBuffer> value = keyValuePair.Value;
			if (key)
			{
				foreach (KeyValuePair<int, CommandBuffer> keyValuePair2 in value)
				{
					int key2 = keyValuePair2.Key;
					CommandBuffer value2 = keyValuePair2.Value;
					key.RemoveCommandBuffer((CameraEvent)key2, value2);
				}
			}
		}
	}

	// Token: 0x04006794 RID: 26516
	private Dictionary<Camera, Dictionary<int, CommandBuffer>> cameras = new Dictionary<Camera, Dictionary<int, CommandBuffer>>();
}
