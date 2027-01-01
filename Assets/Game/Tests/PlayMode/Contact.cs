using Foundation.Networking;
using NUnit.Framework;
using UnityEngine;

namespace Foundation.PlayMode
{
    // Isolated query fixtures. Do not advance or reconfigure the global simulation.
    public sealed class Contact
    {
        readonly Vector3 origin = new Vector3(900,100,900);
        GameObject fixture;

        BoxCollider Block(Vector3 offset, Vector3 size)
        {
            var obj = new GameObject("Block");
            obj.transform.SetParent(fixture.transform);
            obj.transform.position = origin + offset;
            var box = obj.AddComponent<BoxCollider>();
            box.size = size;
            Physics.SyncTransforms();
            return box;
        }

        [SetUp] public void Before() => fixture = new GameObject("Fixture");
        [TearDown] public void After() => Object.DestroyImmediate(fixture);

        [TestCase(30), TestCase(60), TestCase(144)]
        public void FastSweepAndVisualContact(int fps)
        {
            var wall = Block(Vector3.forward*2,new Vector3(2,2,.02f));
            var marker = new GameObject("Contact").transform;
            marker.SetParent(fixture.transform);
            marker.position = origin + Vector3.forward*1.99f;
            var window = new HitWindow(10,12);
            Assert.IsTrue(Physics.SphereCast(origin,.1f,Vector3.forward,out var hit,360f/fps));
            Assert.AreEqual(wall,hit.collider);
            Assert.Less(Vector3.Distance(marker.position,hit.point),.005f);
            Assert.IsFalse(window.Accept(9,42,true));
            Assert.IsTrue(window.Accept(10,42,true));
            Assert.IsFalse(window.Accept(11,42,true));
            Assert.IsFalse(window.Accept(12,99,true));
        }

        [Test]
        public void SlopeStairsAndCornerClearance()
        {
            var ramp = Block(Vector3.zero,new Vector3(3,.1f,3));
            ramp.transform.rotation = Quaternion.Euler(24,0,0);
            Block(Vector3.right*3,new Vector3(1,.4f,1));
            Block(Vector3.right*4,new Vector3(1,.8f,1));
            Block(new Vector3(5,1,0),new Vector3(.2f,2,2));
            Block(new Vector3(4,1,1),new Vector3(2,2,.2f));
            Assert.IsTrue(Physics.Raycast(origin+Vector3.up,Vector3.down,out var slope,2));
            Assert.AreEqual(24,Vector3.Angle(Vector3.up,slope.normal),.1f);
            for (int i=3;i<=4;i++)
            {
                Assert.IsTrue(Physics.Raycast(origin+Vector3.right*i+Vector3.up,Vector3.down,out var step,2));
                Assert.AreEqual(.2f*(i-2),step.point.y-origin.y,.001f);
            }
            Assert.AreEqual(2,Physics.OverlapSphere(origin+new Vector3(4.85f,1,.85f),.15f).Length);
        }

        [Test]
        public void MovingPlatformDoorAndOverlapRecovery()
        {
            var platform = Block(Vector3.down,new Vector3(2,.2f,2));
            var door = Block(Vector3.forward,new Vector3(1,2,.1f));
            Assert.IsTrue(Physics.Raycast(origin,Vector3.down,2));
            Assert.IsTrue(Physics.Raycast(origin,Vector3.forward,2));
            platform.transform.position += Vector3.right*3;
            door.transform.position += Vector3.up*3;
            Physics.SyncTransforms();
            Assert.IsFalse(Physics.Raycast(origin,Vector3.down,2));
            Assert.IsFalse(Physics.Raycast(origin,Vector3.forward,2));
            Assert.IsTrue(Physics.Raycast(origin+Vector3.right*3,Vector3.down,2));
            var body = fixture.AddComponent<CapsuleCollider>();
            var pos = platform.transform.position+Vector3.up*.8f;
            Assert.IsTrue(Physics.ComputePenetration(body,pos,Quaternion.identity,platform,
                platform.transform.position,Quaternion.identity,out var dir,out var depth));
            Assert.IsFalse(Physics.ComputePenetration(body,pos+dir*(depth+.01f),Quaternion.identity,platform,
                platform.transform.position,Quaternion.identity,out _,out _));
        }
    }
}
