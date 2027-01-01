using System.Collections;
using Foundation.Core;
using Foundation.UI;
using Foundation.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Foundation.Bootstrap
{
    public sealed class Session : MonoBehaviour
    {
        sealed class Preferences : IPreference
        {
            public string Locale
            {
                get => PlayerPrefs.GetString("settings.locale", "en-US");
                set { PlayerPrefs.SetString("settings.locale", value); PlayerPrefs.Save(); }
            }
        }

        public Language Language { get; private set; }
        public AssetsService Assets { get; } = new AssetsService();
        public bool Ready { get; private set; }

        IEnumerator Start()
        {
            foreach (var other in FindObjectsByType<Session>())
                if (other != this && other.Language != null) { Destroy(gameObject); yield break; }
            DontDestroyOnLoad(gameObject);
            Language = new Language(Resources.Load<TextAsset>("English").text, new Preferences());
            var view = new GameObject("Loading").AddComponent<LoadingView>();
            view.transform.SetParent(transform);
            view.Show(Language);
            yield return null;
            if (!Application.CanStreamedLevelBeLoaded("Gameplay")) { view.Fail(); yield break; }
            var load = SceneManager.LoadSceneAsync("Gameplay", LoadSceneMode.Single);
            if (load == null) { view.Fail(); yield break; }
            yield return load;
            Ready = true;
            Destroy(view.gameObject);
        }
    }
}

