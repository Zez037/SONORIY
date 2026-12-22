using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace Sonoria
{
    public sealed class GameHud : MonoBehaviour
    {
        public GameSession game;
        public static GameHud Current;
        readonly List<RectTransform> blocks = new List<RectTransform>();
        RectTransform root, page;
        Text status, mission, panelText, skillText, ultText;
        Text[] team = new Text[4];
        RectTransform minimap;
        Text[] markers;
        Text enemyHealth;
        Font font;
        int lastPage = -1;
        readonly Color background = new Color(.035f,.055f,.11f,.88f);
        void Start()
        {
            Current = this;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = new GameObject("Campaign HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform,false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.GetComponent<Canvas>().sortingOrder = 20;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720);
            scaler.matchWidthOrHeight = .5f;
            root = new GameObject("Safe Area",typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(canvas.transform,false);
            var events = new GameObject("UI Events",typeof(EventSystem));
            events.transform.SetParent(transform,false);
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            events.AddComponent<InputSystemUIInputModule>();
#else
            events.AddComponent<StandaloneInputModule>();
#endif
            status = Label(root,"",new Vector2(20,-20),new Vector2(600,38),22);
            mission = Label(root,"",new Vector2(20,-60),new Vector2(620,54),18);
            for(int i=0;i<4;i++)
            {
                int index=i;
                team[i] = Button(root,game.Names[i],new Vector2(20+i*126,-122),new Vector2(120,54),()=>game.Switch(index));
            }
            Button(root,"Карта",new Vector2(-330,-20),new Vector2(100,44),()=>game.Open(1),true);
            Button(root,"Рюкзак",new Vector2(-220,-20),new Vector2(100,44),()=>game.Open(2),true);
            Button(root,"Меню",new Vector2(-110,-20),new Vector2(100,44),()=>game.Open(3),true);
            Button(root,"Удар",new Vector2(-120,-190),new Vector2(105,75),game.Attack,true);
            skillText=Button(root,"E",new Vector2(-240,-220),new Vector2(100,65),()=>{},true);
            skillText.transform.parent.gameObject.AddComponent<HoldSkill>().game=game;
            ultText=Button(root,"Ульта",new Vector2(-125,-100),new Vector2(110,65),game.Ultimate,true);
            Button(root,"Рывок",new Vector2(-245,-310),new Vector2(100,65),game.Dodge,true);
            Button(root,"Парировать",new Vector2(-365,-245),new Vector2(110,65),game.Parry,true);
            Button(root,"Резонатор",new Vector2(-390,-100),new Vector2(145,52),game.Interact,true);
            minimap=Box(root,"Мини-карта",new Vector2(-585,-20),new Vector2(180,120),true);
            minimap.gameObject.AddComponent<Image>().color=background;
            minimap.GetComponent<Image>().raycastTarget=false;
            Label(minimap,"С",new Vector2(82,0),new Vector2(20,25),16);
            Label(minimap,"◆",new Vector2(82,-48),new Vector2(20,25),20).color=Color.white;
            markers=new Text[game.enemies.Length+game.beacons.Length];
            for(int i=0;i<markers.Length;i++) markers[i]=Label(minimap,"•",Vector2.zero,new Vector2(18,18),18);
            enemyHealth=Label(root,"",new Vector2(410,-185),new Vector2(450,35),20);
            page = new GameObject("Panel",typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();
            page.SetParent(root,false);
            page.anchorMin = Vector2.zero; page.anchorMax = Vector2.one;
            page.offsetMin = new Vector2(30,30); page.offsetMax = new Vector2(-30,-30);
            page.GetComponent<Image>().color=background;
            blocks.Add(page);
            panelText=Label(page,"",new Vector2(30,-30),new Vector2(900,170),24);
            Button(page,"Закрыть",new Vector2(-170,-20),new Vector2(150,55),()=>game.Open(0),true);
        }
        public bool Blocks(Vector2 position)
        {
            if(game.Paused)return true;
            foreach(var rect in blocks)
                if(rect && rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect,position))return true;
            return false;
        }
        void Update()
        {
            if(!root)return;
            Rect safe=Screen.safeArea;
            root.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);
            root.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
            root.offsetMin=root.offsetMax=Vector2.zero;
            float nearest=18;
            enemyHealth.text="";
            for(int i=0;i<markers.Length;i++)
            {
                bool enemy=i<game.enemies.Length;
                Transform target=enemy?game.enemies[i].transform:game.beacons[i-game.enemies.Length];
                Vector3 delta=target.position-game.player.transform.position;
                bool visible=target.gameObject.activeInHierarchy && Mathf.Abs(delta.x)<32 && Mathf.Abs(delta.z)<20;
                markers[i].enabled=visible;
                markers[i].color=enemy?new Color(1,.4f,.3f):Color.cyan;
                markers[i].rectTransform.anchoredPosition=new Vector2(82+delta.x*2.4f,-48+delta.z*2.4f);
                if(enemy && target.gameObject.activeInHierarchy && delta.magnitude<nearest)
                {
                    nearest=delta.magnitude;
                    var foe=game.enemies[i];
                    enemyHealth.text=(foe.boss?"Босс · фаза "+foe.Phase:"Тихий")+"  "+Mathf.CeilToInt(foe.Health)+" / "+foe.Maximum;
                    if(foe.boss && !game.BossUnlocked)enemyHealth.text="Босс · нужны 3 резонатора и 6 побед";
                }
            }
            status.text="SONORIA  /  "+game.Area+"  /  "+game.Names[game.Active]+"  HP "+Mathf.CeilToInt(game.Health[game.Active]);
            mission.text=game.Notice;
            skillText.text=game.Cooldown>0 ? "E · "+game.Cooldown.ToString("0.0") : "E";
            ultText.text="Ульта · "+Mathf.FloorToInt(game.Energy[game.Active]);
            for(int i=0;i<4;i++) {team[i].text=game.Names[i]+" · "+Mathf.CeilToInt(game.Health[i]); team[i].color=i==game.Active?Color.cyan:Color.white;}
            blocks.RemoveAll(rect => !rect);
            if(lastPage==game.panel)return;
            lastPage=game.panel;
            page.gameObject.SetActive(game.Paused);
            for(int i=page.childCount-1;i>=2;i--) Destroy(page.GetChild(i).gameObject);
            if(game.panel==1)
            {
                panelText.text="КАРИДАН\nАктивированные резонаторы позволяют перемещаться\nСевер — руины · Восток — лес · Запад — порт";
                string[] names={"Город","Лес","Руины"};
                for(int i=0;i<3;i++){int index=i;Button(page,names[i]+((game.BeaconMask&(1<<i))!=0?" · открыт":" · закрыт"),new Vector2(50+i*280,-240-i*35),new Vector2(250,80),()=>game.Travel(index));}
            }
            if(game.panel==2)
            {
                panelText.text="ИНВЕНТАРЬ\nОсколки · "+game.Shards+"\nВосстановление команды +40 HP стоит 10 осколков";
                Button(page,"Восстановить",new Vector2(50,-260),new Vector2(230,70),()=>{game.Heal();lastPage=-1;});
            }
            if(game.panel==3)
            {
                panelText.text="ЗАДАНИЯ И НАСТРОЙКИ\nАктивируйте 3 резонатора · Победите 6 Тихих · Найдите босса на севере\n"+(game.Victory?"Босс побеждён":"Финальная схватка ещё впереди");
                Button(page,"30 кадров/с",new Vector2(50,-260),new Vector2(220,65),()=>Application.targetFrameRate=30);
                Button(page,"60 кадров/с",new Vector2(290,-260),new Vector2(220,65),()=>Application.targetFrameRate=60);
                Button(page,"Звук вкл/выкл",new Vector2(530,-260),new Vector2(250,65),()=>AudioListener.volume=AudioListener.volume>0?0:1);
            }
        }
        Text Button(Transform parent,string title,Vector2 position,Vector2 size,UnityAction action,bool right=false)
        {
            var rect=Box(parent,title,position,size,right);
            rect.gameObject.AddComponent<Image>().color=background;
            var button=rect.gameObject.AddComponent<Button>();
            button.onClick.AddListener(action);
            blocks.Add(rect);
            var label=Label(rect,title,Vector2.zero,size,20);
            label.alignment=TextAnchor.MiddleCenter;
            return label;
        }
        Text Label(Transform parent,string value,Vector2 position,Vector2 size,int fontsize)
        {
            var rect=Box(parent,"Text",position,size,false);
            var text=rect.gameObject.AddComponent<Text>();
            text.font=font;text.fontSize=fontsize;text.color=Color.white;text.text=value;text.raycastTarget=false;
            return text;
        }
        RectTransform Box(Transform parent,string title,Vector2 position,Vector2 size,bool right)
        {
            var rect=new GameObject(title,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);rect.anchorMin=rect.anchorMax=new Vector2(right?1:0,1);
            rect.pivot=new Vector2(0,1);rect.anchoredPosition=position;rect.sizeDelta=size;
            return rect;
        }
        void OnDestroy(){if(Current==this)Current=null;}
    }
}
