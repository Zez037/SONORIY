using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Sonoria.Editor
{
    internal sealed partial class StageArt
    {
        internal void Campaign(GameObject environment, GameObject rig, PlayerMotor player)
        {
            var world = environment.transform;
            var session = rig.AddComponent<GameSession>();
            session.player = player;
            Part(world,box,jade,0,-1.1f,45,190,2,190,true);
            Part(world,box,slate,-112,-2,30,30,.2f,210);
            Part(world,box,tile,0,-.015f,52,10,.1f,145);
            Part(world,box,tile,0,-.01f,29,150,.1f,7);
            for(int i=0;i<12;i++)
            {
                float x=(i%2==0?-1:1)*(18+(i/6)*14);
                float z=24+(i/2)*10;
                Part(world,box,snow,x,3,z,7,6,6,true);
                Part(world,spire,blue,x,7,z,10,3.8f,9);
                Part(world,box,brass,x,5.5f,z-3.1f,6,.22f,.2f);
                for(int w=-1;w<=1;w++) Part(world,box,mint,x+w*1.6f,3.7f,z-3.05f,.7f,1.3f,.04f);
            }
            var random=new System.Random(1842);
            for(int i=0;i<90;i++)
            {
                float x=42+(float)random.NextDouble()*45;
                float z=-30+(float)random.NextDouble()*115;
                Part(world,drum,slate,x,1.8f,z,.65f,3.6f,.65f,true);
                Part(world,spire,i%3==0?blue:jade,x,5,z,4.5f,7,4.5f);
            }
            for(int i=0;i<8;i++)
            {
                float z=-20+i*12;
                Part(world,box,brass,-84,.04f,z,25,.25f,4,true);
                Part(world,box,slate,-87,1.1f,z,13,1.6f,2.5f);
                Part(world,drum,snow,-87,4,z,.15f,7,.15f);
                Part(world,box,tileB,-86,5,z,3.4f,4,.1f);
            }
            for(int i=0;i<15;i++)
            {
                float a=i*Mathf.PI*2/15;
                Part(world,spire,slate,Mathf.Sin(a)*88,-1,95+Mathf.Cos(a)*22,16,24+i%4*6,18);
            }
            for(int i=0;i<8;i++) Pillar(world,-15+i*4.3f,98,4+i%3);
            Part(world,box,blue,0,.0f,106,28,.2f,25,true);
            var beaconList=new List<Transform>();
            Vector3[] locations={new Vector3(3,1.4f,20),new Vector3(48,1.4f,30),new Vector3(0,1.4f,84)};
            foreach(var position in locations)
            {
                Part(world,drum,brass,position.x,.12f,position.z,3,.25f,3);
                beaconList.Add(Part(world,gem,mint,position.x,position.y,position.z,.9f,2.4f,.9f));
            }
            session.beacons=beaconList.ToArray();
            var enemyList=new List<SilentEnemy>();
            for(int i=0;i<15;i++)
            {
                Vector3 location=i<6?new Vector3(12+(i%3)*6,.3f,65+i/3*8):new Vector3(40+i%3*8,.3f,12+i/3*9);
                enemyList.Add(Enemy(world,location,i%3,false));
            }
            enemyList.Add(Enemy(world,new Vector3(0,.3f,106),0,true));
            session.enemies=enemyList.ToArray();
            session.weapons=new Transform[4];
            var hand=player.pose.elbows[1];
            for(int i=0;i<4;i++)
            {
                var weapon=Node(hand,"ВРЕМЕННО · оружие "+i,new Vector3(0,-.3f,.1f));
                session.weapons[i]=weapon;
                Material color=i==0?plum:i==1?mint:i==2?blue:coral;
                Part(weapon,drum,color,0,0,.6f,.06f,1.4f,.06f,pitch:90);
                if(i==0) Part(weapon,gem,snow,.3f,0,1.15f,.12f,.9f,.22f,roll:90);
                if(i==1)
                {
                    Part(weapon,drum,brass,0,0,1.15f,.6f,.13f,.6f,pitch:90);
                    Part(weapon,box,mint,.16f,0,.2f,.4f,.12f,.13f);
                }
                if(i>=2) Part(weapon,gem,color,0,0,1,.28f,1.1f,.14f,pitch:90);
            }
            var pulse=Part(null,drum,mint,0,0,0,1,.04f,1).gameObject;
            pulse.name="Echo Pulse";pulse.AddComponent<EchoEffect>();
            session.effectPrefab=PrefabUtility.SaveAsPrefabAsset(pulse,StageBuilder.Root+"/EchoPulse.prefab");
            Object.DestroyImmediate(pulse);
        }
        SilentEnemy Enemy(Transform world,Vector3 position,int kind,bool boss)
        {
            var root=Node(world,boss?"ВРЕМЕННО · босс без имени":"Тихий",position);
            var controller=root.gameObject.AddComponent<CharacterController>();
            controller.height=boss?3.5f:2.5f;controller.center=Vector3.up*controller.height*.5f;
            controller.radius=boss?.85f:.38f;controller.stepOffset=.3f;
            var enemy=root.gameObject.AddComponent<SilentEnemy>();enemy.kind=kind;enemy.boss=boss;
            var model=Node(root,"Body",Vector3.zero);
            if(boss)model.localScale=Vector3.one*1.45f;
            Part(model,taper,plum,0,1.4f,0,.65f,.85f,.36f);
            Part(model,gem,snow,0,2.08f,0,.39f,.66f,.32f);
            Part(model,gem,brass,0,2.1f,.18f,.12f,.25f,.03f);
            enemy.arms=Node(model,"Arms",new Vector3(0,1.78f,0));
            for(int s=-1;s<=1;s+=2)
            {
                Part(model,spire,plum,s*.19f,.6f,0,.14f,1.2f,.17f,roll:180);
                Part(model,gem,brass,s*.19f,.1f,0,.1f,.3f,.1f);
                Part(enemy.arms,taper,plum,s*.46f,-.5f,0,.18f,1.3f,.18f,roll:s*18);
                Part(enemy.arms,spire,brass,s*.65f,-1.15f,0,.15f,.45f,.13f,roll:180);
            }
            var warning=Part(root,drum,coral,0,.03f,0,boss?9:4.8f,.015f,boss?9:4.8f);
            warning.name="Warning";
            return enemy;
        }
    }
}
