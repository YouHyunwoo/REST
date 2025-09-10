using System.IO;
using TMPro;
using UnityEngine;

namespace Desktop.Controller
{
    public class BackgroundController : MonoBehaviour
    {
        [SerializeField] Data.BackgroundData backgroundData;
        [SerializeField] View.Background backgroundView;
        [SerializeField] DarkModeController darkModeController;
        [SerializeField] GameObject loadingView;
        [SerializeField] GameObject errorView;
        [SerializeField] TMP_InputField lightModeUrlInputField;
        [SerializeField] TMP_InputField darkModeUrlInputField;

        Model.ImageFetcher imageFetcher;

        void Awake()
        {
            imageFetcher = new();

            lightModeUrlInputField.text = backgroundData.LightModeImageUrl;
            darkModeUrlInputField.text = backgroundData.DarkModeImageUrl;
        }

        public void OnFetchButtonClicked()
        {
            backgroundView.ShowLoading();

            var bundleName = "nature";
            var lightModelImageUrl = lightModeUrlInputField.text;
            var darkModelImageUrl = darkModeUrlInputField.text;

            _ = FetchImages(bundleName, lightModelImageUrl, darkModelImageUrl);
        }

        async Awaitable FetchImages(string bundleName, string lightModelImageUrl, string darkModeImageUrl)
        {
            var lightModeImageTexture2D = await imageFetcher.FetchImage(lightModelImageUrl);
            var darkModeImageTexture2D = await imageFetcher.FetchImage(darkModeImageUrl);

            if (lightModeImageTexture2D == null || darkModeImageTexture2D == null)
            {
                Debug.LogError("Failed to fetch images.");
                backgroundView.ShowError();
                return;
            }

            SaveImage(bundleName, lightModeImageTexture2D, "light");
            SaveImage(bundleName, darkModeImageTexture2D, "dark");

            var lightModeSprite = Sprite.Create(lightModeImageTexture2D, new Rect(0, 0, lightModeImageTexture2D.width, lightModeImageTexture2D.height), new Vector2(0.5f, 0.5f), 100.0f);
            var darkModeSprite = Sprite.Create(darkModeImageTexture2D, new Rect(0, 0, darkModeImageTexture2D.width, darkModeImageTexture2D.height), new Vector2(0.5f, 0.5f), 100.0f);

            backgroundView.SetLightModeSprite(lightModeSprite);
            backgroundView.SetDarkModeSprite(darkModeSprite);
            backgroundView.UpdateImage();

            backgroundView.HideLoading();
        }

        void SaveImage(string bundleName, Texture2D texture2D, string name)
        {
            string fileName = name + ".png";
            string path = Path.Combine(Application.dataPath, "Resources", "Images", "Background", bundleName, fileName);

            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }

            if (File.Exists(path)) { File.Delete(path); }

            File.WriteAllBytes(path, texture2D.EncodeToPNG());
        }
    }
}