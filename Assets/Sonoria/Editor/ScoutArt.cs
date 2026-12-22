using UnityEngine;

namespace Sonoria.Editor
{
    internal sealed partial class StageArt
    {
        internal ScoutPose Scout(Transform parent)
        {
            var root = Node(parent, "ВРЕМЕННО • Манекен", Vector3.up * .87f);
            var pose = root.gameObject.AddComponent<ScoutPose>();
            var body = pose.torso = Node(root, "Spine", Vector3.zero);
            Part(body, taper, blue, 0,.29f,0, .438f,.5f,.27f);
            Part(body, shell, snow, 0,.421f,0, .48f,.22f,.31f);
            Part(body, gem, brass, 0,.367f,-.152f, .16f,.22f,.05f);
            Part(body, gem, mint, 0,.367f,-.18f, .08f,.137f,.028f);
            Part(body, flare, plum, 0,.052f,0, .428f,.221f,.297f);
            Part(body, drum, brass, 0,.145f,0, .381f,.055f,.29f);
            Part(body, drum, plum, 0,.54f,0, .167f,.14f,.17f);
            Part(body, shell, coral, 0,.542f,0, .45f,.144f,.403f);

            var head = pose.head = Node(body, "Helm", new Vector3(0,.55f,0));
            Part(head, shell, snow, 0,.208f,0, .445f,.422f,.405f);
            Part(head, shell, plum, 0,.186f,.101f, .42f,.244f,.297f);
            Part(head, taper, blue, 0,.13f,-.057f, .444f,.24f,.361f);
            Part(head, gem, brass, 0,.165f,-.243f, .117f,.189f,.052f);
            Part(head, gem, mint, 0,.165f,-.271f, .053f,.118f,.019f);

            pose.scarf = Node(body, "Silk", new Vector3(-.075f,.54f,-.183f));
            Part(pose.scarf, box, coral, 0,-.217f,0, .153f,.444f,.026f);
            pose.tail = Node(pose.scarf, "Hem", Vector3.down * .43f);
            Part(pose.tail, box, coral, 0,-.167f,0, .148f,.344f,.025f);
            Part(pose.tail, box, brass, 0,-.29f,0, .15f,.033f,.028f);
            pose.thighs = new Transform[2];
            pose.shins = new Transform[2];
            pose.arms = new Transform[2];
            pose.elbows = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int s = i == 0 ? -1 : 1;
                Part(head, gem, mint, s*.087f,.19f,.241f, .055f,.081f,.028f);
                Part(head, spire, brass, s*.201f,.317f,-.044f, .107f,.4f,.089f, roll: -s*19, pitch: -22);
                Part(head, gem, snow, s*.217f,.188f,-.018f, .127f,.262f,.249f);
                var arm = pose.arms[i] = Node(body, "Shoulder " + i, new Vector3(s*.242f,.456f,0));
                Part(arm, taper, plum, 0,-.144f,0, .125f,.288f,.135f);
                Part(arm, shell, snow, 0,-.061f,0, .177f,.193f,.189f);
                var elbow = pose.elbows[i] = Node(arm, "Elbow", Vector3.down*.275f);
                Part(elbow, taper, blue, 0,-.124f,0, .141f,.273f,.143f);
                Part(elbow, drum, brass, 0,-.218f,0, .129f,.039f,.132f);
                Part(elbow, shell, plum, 0,-.304f,0, .122f,.158f,.134f);
                var thigh = pose.thighs[i] = Node(root, "Hip " + i, new Vector3(s*.101f,0,0));
                Part(thigh, taper, plum, 0,-.192f,0, .178f,.401f,.188f);
                Part(thigh, drum, brass, 0,-.284f,0, .162f,.041f,.174f);
                var shin = pose.shins[i] = Node(thigh, "Knee", Vector3.down*.378f);
                Part(shin, taper, blue, 0,-.211f,0, .17f,.46f,.177f);
                Part(shin, shell, snow, 0,-.125f,0, .183f,.27f,.191f);
                Part(shin, shell, plum, 0,-.422f,.045f, .158f,.145f,.27f);
            }
            pose.Tick(0, 0, true, 0);
            return pose;
        }
    }
}
