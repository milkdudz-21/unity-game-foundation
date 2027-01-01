using System.Collections;
using Foundation.Bootstrap;
using Foundation.Core;
using Foundation.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Foundation.PlayMode
{
    public sealed class Flow
    {
        [UnityTest, Timeout(30000)]
        public IEnumerator BootAndRelease()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            var session = Object.FindAnyObjectByType<Session>();
            Assert.IsNotNull(session);
            for (int i=0; i<600 && !session.Ready; i++) yield return null;
            Assert.IsTrue(session.Ready);
            Assert.AreEqual("Gameplay",SceneManager.GetActiveScene().name);
            yield return null;
            Assert.IsNull(Object.FindAnyObjectByType<LoadingView>());
            var task = session.Assets.Load<TextAsset>("sample/palette");
            yield return new WaitUntil(()=>task.IsCompleted);
            var lease = task.Result;
            Assert.AreEqual("#122135",lease.Value.text.Trim());
            lease.Dispose();
            lease.Dispose();
            Assert.Throws<System.ObjectDisposedException>(()=> { var unused = lease.Value; });
            Object.Destroy(session.gameObject);
            yield return null;
        }

        [TestCase(1280,720), TestCase(1920,1080), TestCase(3440,1440), TestCase(1024,768)]
        public void SafeArea(int width,int height)
        {
            Assert.AreEqual(new Vector4(12,10,20,8),LoadingView.Insets(new Rect(12,8,width-32,height-18),width,height));
        }

        [Test]
        public void DeviceSwitchAndMenuBack()
        {
            var n = new Navigation();
            n.Open("pause","resume");
            n.Open("inventory","equipment");
            foreach (var pair in new[] {("Mouse","pointer"),("Gamepad","controller"),("Touchscreen","touch")})
            {
                var device = InputSystem.AddDevice(pair.Item1);
                try { Assert.AreEqual(pair.Item2,LoadingView.Classify(device)); }
                finally { InputSystem.RemoveDevice(device); }
                Assert.IsFalse(n.CanSubmit("inventory",State.Busy,true));
                Assert.IsFalse(n.CanSubmit("inventory",State.Focus,false));
            }
            Assert.IsTrue(n.Close("inventory"));
            Assert.AreEqual("resume",n.Focus);
        }

        sealed class Pref : IPreference { public string Locale { get; set; } }

        [UnityTest]
        public IEnumerator LocalesAndGlyphs()
        {
            var table = Resources.Load<TextAsset>("English").text;
            var l = new Language(table,new Pref());
            var view = new GameObject().AddComponent<LoadingView>();
            view.Show(l);
            var label = view.GetComponent<UIDocument>().rootVisualElement.Q<Label>();
            foreach (var id in new[] {"en-US","en-XA","ar-XB"})
            {
                l.Select(id);
                yield return null;
                Assert.AreEqual(l.Text("boot.loading"),label.text);
                Assert.Greater(label.layout.width,0);
                Assert.AreEqual(l.Rtl ? LanguageDirection.RTL : LanguageDirection.LTR, view.GetComponent<UIDocument>().rootVisualElement.languageDirection);
                if (!Application.isBatchMode)
                {
                    System.IO.Directory.CreateDirectory("Results");
                    ScreenCapture.CaptureScreenshot("Results/"+id+".png");
                    yield return null;
                }
            }
            view.Fail();
            Assert.AreEqual(l.Text("boot.failure"),label.text);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            foreach (var line in table.Split('\n'))
                if (line.Contains("|")) foreach (var ch in line.Split('|')[1])
                    Assert.IsTrue(font.HasCharacter(ch),ch.ToString());
            Object.Destroy(view.gameObject);
            yield return null;
        }
    }
}

