using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class NativeShareLinks : MonoBehaviour
{
    public static NativeShareLinks instance;

	public string gameLink = "https://example.com/yourgame";
	public string shareSubject = "Estimation Kingdom!";
	public string shareText = "I found this amazing game, you should try it out!";
	public Texture2D gameImageTexture;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}

	public void ClickShare(string _sharemessage)
    {
        instance.StartCoroutine(ShareMessage());

        IEnumerator ShareMessage()
        {
            yield return new WaitForEndOfFrame();

			ShareGameLinkWithImage(_sharemessage);
		}
    }

	private void ShareGameLinkWithImage(string _sharemessage)
	{
		// Create a RenderTexture to temporarily render the texture
		RenderTexture tempRenderTexture = RenderTexture.GetTemporary(gameImageTexture.width, gameImageTexture.height);

		// Blit the source texture to the RenderTexture
		Graphics.Blit(gameImageTexture, tempRenderTexture);

		// Create a new Texture2D to hold the uncompressed texture data
		Texture2D uncompressedTexture = new Texture2D(gameImageTexture.width, gameImageTexture.height, TextureFormat.ARGB32, false);

		// Read the pixels from the RenderTexture into the Texture2D
		RenderTexture.active = tempRenderTexture;
		uncompressedTexture.ReadPixels(new Rect(0, 0, gameImageTexture.width, gameImageTexture.height), 0, 0);
		uncompressedTexture.Apply();

		// Encode the uncompressed Texture2D to a supported format (e.g., PNG)
		byte[] imageData = uncompressedTexture.EncodeToPNG();

		// Convert Texture2D to byte array
		// byte[] imageData = gameImageTexture.EncodeToPNG();

		// Creating path to store uploaded image
		string path = Path.Combine(Application.temporaryCachePath, "sharedImage.png");
		File.WriteAllBytes(path, imageData);
		
		// Share with subject, text, and image
		new NativeShare().SetSubject(shareSubject).SetText(_sharemessage)
						 .AddFile(path, null)
						 .SetCallback((result, shareTarget) =>
						 {
							 Debug.Log("Share result: " + result + ", selected app: " + shareTarget);
						 }).Share();

		// Debugging message which is sent from one user to other users (friends || new users)
		Debug.Log(_sharemessage);
	}

}

