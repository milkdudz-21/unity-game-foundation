using System;
using Foundation.Core;
using Foundation.Networking;
using NUnit.Framework;

namespace Foundation.EditMode
{
    public sealed class Contracts
    {
        sealed class Pref : IPreference { public string Locale { get; set; } }

        [Test]
        public void FallbackExpansionDirectionAndPersistence()
        {
            var pref = new Pref { Locale = "unknown" };
            var data = System.IO.File.ReadAllText("Assets/Game/UI/Resources/English.txt");
            var l = new Language(data,pref);
            Assert.AreEqual("en-US",l.Id);
            Assert.AreEqual(l.Text("common.unavailable"),l.Text("private.id"));
            Assert.AreEqual("1 save", l.Count("save.slots",1));
            Assert.AreEqual("1,200 saves", l.Count("save.slots",1200));
            Assert.AreEqual(l.Text("input.other"),l.Variant("input","touch"));
            var normal = l.Text("boot.failure");
            l.Select("en-XA");
            Assert.Greater(l.Text("boot.failure").Length, normal.Length*2);
            l.Select("ar-XB");
            Assert.IsTrue(new Language(data,pref).Rtl);
            Assert.IsTrue(l.Text("boot.loading").StartsWith("\u2067",StringComparison.Ordinal));
        }

        [Test]
        public void ModalOwnsInputAndRestoresFocus()
        {
            var n = new Navigation();
            Assert.IsTrue(n.Open("title","play"));
            n.Remember("title","settings");
            Assert.IsTrue(n.Open("settings","audio"));
            Assert.IsFalse(n.Open("settings","audio"));
            n.Open("confirm","cancel");
            Assert.IsFalse(n.Close("title"));
            Assert.IsFalse(n.CanSubmit("title",State.Focus,true));
            foreach (State state in Enum.GetValues(typeof(State)))
            {
                Assert.IsFalse(n.CanSubmit("confirm",state,false));
                Assert.AreEqual(state==State.Idle || state==State.Selected || state==State.Hover || state==State.Focus,
                    n.CanSubmit("confirm",state,true));
            }
            Assert.IsTrue(n.Close("confirm"));
            Assert.AreEqual("audio",n.Focus);
            Assert.IsTrue(n.Close("settings"));
            Assert.AreEqual("settings",n.Focus);
        }

        [Test]
        public void ServerWindowIsHalfOpenAndUnique()
        {
            var w = new HitWindow(3,6);
            Assert.IsFalse(w.Accept(2,1,true));
            Assert.IsFalse(w.Accept(3,1,false));
            Assert.IsTrue(w.Accept(3,1,true));
            Assert.IsFalse(w.Accept(5,1,true));
            Assert.IsTrue(w.Accept(5,2,true));
            Assert.IsFalse(w.Accept(6,3,true));
        }
    }
}
