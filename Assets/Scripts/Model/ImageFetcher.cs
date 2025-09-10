using UnityEngine;
using UnityEngine.Networking;

namespace Desktop.Model
{
    public class ImageFetcher
    {
        public async Awaitable<Texture2D> FetchImage(string url)
        {
            var www = UnityWebRequestTexture.GetTexture(url);
            await www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
                return null;
            }
            else
            {
                if (www.downloadHandler is not DownloadHandlerTexture downloadHandlerTexture)
                {
                    Debug.LogError("DownloadHandlerTexture is null");
                    return null;
                }

                return downloadHandlerTexture.texture;
            }
        }
    }
}