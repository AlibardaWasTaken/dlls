using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QuanLib;
using System.IO;
using System.Linq;

namespace Mod{
    public class Mod{
        public const string QuanLibDLL = "QuanLib.dll";
        public static Dictionary<Map, string> MapOrigin = new Dictionary<Map, string>();
        public static void OnLoad()
        {
            Production.State=true;
            Production.Name="Batrix Studio";
            Production.Links=new Dictionary<string, string>()
            {
                {"Discord","https://discord.gg/batrixstudio"},
                {"Patreon","https://patreon.com/BatrixStudio"},
                {"Boosty","https://boosty.to/batrixgroup"},
            };
            Production.ShowAds();
        }
        public static void Main()
        {
            new GameObject("Handler").AddComponent<DimensionSystem.Handler>();

            ModAPI.Register(
                new Modification(){
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Reality Controller",
                    DescriptionOverride = "Warp through realities, and create them!",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("itemthumb.png"),
                    AfterSpawn = (Instance) =>{
                        Instance.AddComponent<DimensionController>();
                        PhysicalBehaviour PB = Instance.GetComponent<PhysicalBehaviour>();
                        GameObject.Destroy(Instance.GetComponent<Collider2D>());
                        PB.spriteRenderer.sprite = ModAPI.LoadSprite("controller.png");
                        Functions.CreateCollider(PB.spriteRenderer);
                        PB.RefreshOutline();
                    }
                }
            );
        }
    }
    public class DimensionController : MonoBehaviour
    {
        public PhysicalBehaviour PB;
        private GameObject Killzone;
        private GameObject Forcefield;
        public void Start()
        {
            Killzone=Instantiate(Resources.Load<GameObject>("Prefabs/Killzone"), transform);
            Forcefield=Instantiate(ABloader.LoadFromAB<GameObject>(ABloader.LoadFromFile("forcefield"),"ForceField"), transform);
            Forcefield.transform.localScale=Vector3.one*.23f;
            Forcefield.transform.localPosition=Vector3.zero;
            Forcefield.SetActive(false);
            
            SpriteRenderer SR = Killzone.GetComponent<SpriteRenderer>();
            SR.color=new Color(0,1,0,SR.color.a);

            PB=gameObject.GetComponent<PhysicalBehaviour>();

            PB.ContextMenuOptions.Buttons.Add(new ContextMenuButton("createdimension", "Create new Reality", "Create new Reality", () =>
            {
                Utils.OpenTextInputDialog("My Reality", Global.main, (_,i) =>
                {
                    i=i.ToUpper();
                    if (!DimensionSystem.Exist.TryGetValue(i, out DimensionSystem DS))
                    {
                        Functions.CreateCyclingDialog("Choose a Map\n<b>CUSTOM MAPS DON'T WORK (For now)</b>", DimensionSystem.Handler.Maps.Select((j) =>
                        {
                            return new DialogButton(j.Key, true, () =>
                            {
                                DimensionSystem.CreateNew(i,j.Value.UniqueIdentity);
                                ModAPI.Notify($"<color=green>NEW REALITY CREATED : {i}");
                                UISoundBehaviour.Main.Blip();
                            });
                        }).ToArray(),5);
                    }
                    else
                    {
                        ModAPI.Notify("<color=red>THIS REALITY ALREADY EXISTS");
                        UISoundBehaviour.Main.Error();
                    }
                }, "Enter Reality Name", "Reality's Name");
            }));

            PB.ContextMenuOptions.Buttons.Add(new ContextMenuButton("enterdimension", "Enter a Reality", "Enter a Reality", () =>
            {
                Utils.OpenTextInputDialog(DimensionSystem.Current.name, Global.main, (_,i) =>
                {
                    i=i.ToUpper();
                    if (DimensionSystem.Exist.TryGetValue(i, out DimensionSystem DS))
                    {
                        StartCoroutine(EnterDimension(false, DS));
                    }
                    else
                    {
                        ModAPI.Notify("<color=red>THIS REALITY DOES NOT EXIST");
                        UISoundBehaviour.Main.Error();
                    }
                }, "Enter Reality Name (Not case sensitive)", DimensionSystem.Main.name);
            }));

            PB.ContextMenuOptions.Buttons.Add(new ContextMenuButton("exitdimension", "Go to Previous Reality", "Go to Previous Reality", () =>
            {
                if (DimensionSystem.Chain.Count==1 && DimensionSystem.Current == DimensionSystem.Void)
                {
                    ModAPI.Notify("<color=red>ERRROR");
                    UISoundBehaviour.Main.Error();
                    return;
                }
                StartCoroutine(EnterDimension(true));
            }));
        }
        IEnumerator EnterDimension(bool isExit, DimensionSystem DS=null)
        {
            Forcefield.SetActive(true);
            yield return new WaitForSeconds(1);
            Forcefield.SetActive(false);
            if (isExit) DS = DimensionSystem.Chain[DimensionSystem.Chain.Count-2];
            Debug.Log(1);
            foreach (Collider2D coll in Physics2D.OverlapCircleAll(transform.position, transform.localScale.y)) DimensionSystem.Bring(coll.gameObject,DS);
            ModAPI.CreateParticleEffect("Disintegration", transform.position);
            Debug.Log(2);
            if (isExit) DimensionSystem.Current.Exit();
            else DS.Enter();
            Debug.Log(3);
        }
        bool Usable=true;
        public void Use()
        {
            if (!Usable) return;
            StartCoroutine(Functions.CreateText($"CURRENT REALITY : {DimensionSystem.Current.name}", transform, 5, Color.white));
            StartCoroutine(shit());
        }
        IEnumerator shit()
        {
            Usable=false;
            yield return new WaitForSeconds(1);
            Usable=true;
        }
        public void Update()
        {
            Killzone.transform.localScale = Vector3.one*transform.localScale.y*2;
        }
    }
    public class DimensionSystem : MonoBehaviour{
        public static DimensionSystem Current{get{
            return Chain.Last();
        }}
        public static Dictionary<string,DimensionSystem> Exist = new Dictionary<string, DimensionSystem>();
        public const string MAIN = "MAIN";
        public const string VOID = "VOID";
        public static DimensionSystem Main;
        public static DimensionSystem Void;
        public static readonly List<DimensionSystem> Chain = new List<DimensionSystem>();
        public string MapID;
        public static DimensionSystem CreateNew(string Name, string MapID)
        {
            if (Exist.TryGetValue(Name, out DimensionSystem res_)) return res_;
            GameObject Handler = new GameObject("Handler");
            DimensionSystem res = Handler.AddComponent<DimensionSystem>();
            res.name=Name;
            res.MapID=MapID;
            Exist[Name]=res;
            return res;
        }
        public static void Bring(GameObject i, DimensionSystem DS){
            Objects o = Register(i);
            if (o != null) o.Dimension = DS;
        }
        public void Enter(){
            if (Current==this) return;
            Chain.Add(this);
        }
        public void Exit(){
            if (Current!=this || (Chain.Count==1 && this==Void)) return;
            Chain.RemoveAt(Chain.Count-1);
        }
        const string TAG = "HandlerRealityPlayground";
        public static Objects Register(GameObject obj)
        {
            Transform child = obj.transform.root.Find(TAG);
            if (child) return child.GetComponent<Objects>();
            GameObject idk = new GameObject(TAG);
            idk.transform.SetParent(obj.transform.root);
            Objects res = idk.AddComponent<Objects>();
            res.Dimension=Current;
            idk.AddComponent<Optout>();
            return res;
        }
        public class Handler : MonoBehaviour{
            public Map OrigMap;
            public static Handler Main;
            public static Dictionary<string,Map> Maps = new Dictionary<string, Map>();
            public void Start(){
                foreach (Map mp in MapRegistry.GetAllMaps()) Maps[mp.name]=mp;

                Main=this;

                Chain.Clear();
                Exist.Clear();

                OrigMap = MapLoaderBehaviour.CurrentMap;
                DimensionSystem.Main=CreateNew(MAIN, OrigMap.UniqueIdentity);
                Void=CreateNew(VOID, "265b1c13-c372-4ea4-8448-09731f0b0985");

                Chain.Add(Void);
                Chain.Add(DimensionSystem.Main);

                StartCoroutine(Add());
            }
            IEnumerator Add(){
                while (true){
                    foreach (PhysicalBehaviour a in GameObject.FindObjectsOfType<PhysicalBehaviour>()){
                        if (a.gameObject.layer!=11) Register(a.gameObject);
                    }
                    yield return new WaitForSeconds(1f);
                }
            }
            public void Update(){
                if (Global.main.GetPausedMenu())return;
                Map t = Current==null?OrigMap:MapRegistry.GetMap(Current.MapID);
                if (t!=MapLoaderBehaviour.CurrentMap){
                    MapLoaderBehaviour.CurrentMap = t;
                    FindObjectOfType<MapLoaderBehaviour>().Load();
                }
            }
        }
        public class Objects : MonoBehaviour{
            public DimensionSystem Dimension;
            private GameObject obj;
            public void Start()
            {
                obj=transform.root.gameObject;
            }
            public void FixedUpdate(){
                if (obj.gameObject.tag=="World"){
                    Destroy(this);
                    return;
                }
                if (Dimension==Current) Show();
                else Hide();
            }
            private bool Present = true;
            private readonly Dictionary<PhysicalBehaviour, RigidbodyType2D> OrigStatePB = new Dictionary<PhysicalBehaviour, RigidbodyType2D>();
            private readonly Dictionary<PhysicalBehaviour, Vector2> OrigVelo = new Dictionary<PhysicalBehaviour, Vector2>();
            private readonly Dictionary<PhysicalBehaviour, float> OrigTorque = new Dictionary<PhysicalBehaviour, float>();
            private readonly Dictionary<Renderer, bool> OrigStateSR = new Dictionary<Renderer, bool>();
            private readonly Dictionary<Collider2D, bool> OrigStateColl = new Dictionary<Collider2D, bool>();
            private readonly Dictionary<GameObject, int> OrigLayer = new Dictionary<GameObject, int>();
            private void RefreshDict(){
                OrigStatePB.Clear();
                OrigVelo.Clear();
                OrigTorque.Clear();
                OrigStateSR.Clear();
                OrigStateColl.Clear();
                OrigLayer.Clear();
            }
            private void Hide(){
                if (!Present) return;
                RefreshDict();
                obj.transform.position-=Vector3.one*1000;
                foreach (PhysicalBehaviour PB in obj.GetComponentsInChildren<PhysicalBehaviour>(true)){
                    if (PB.rigidbody){
                        OrigStatePB[PB] = PB.rigidbody.bodyType;
                        OrigVelo[PB] = PB.rigidbody.velocity;
                        OrigTorque[PB] = PB.rigidbody.angularVelocity;
                        PB.rigidbody.bodyType = RigidbodyType2D.Static;
                    }
                    OrigLayer[PB.gameObject]=PB.gameObject.layer;
                    PB.gameObject.layer=1;
                }
                foreach (Renderer PB in obj.GetComponentsInChildren<Renderer>(true)){
                    OrigStateSR[PB] = PB.enabled;
                    PB.enabled = false;
                }
                foreach (Collider2D PB in obj.GetComponentsInChildren<Collider2D>(true)){
                    OrigStateColl[PB] = PB.enabled;
                    PB.enabled = false;
                }
                Present=false;
            }
            private void Show(){
                if (Present) return;
                obj.transform.position+=Vector3.one*1000;
                foreach (PhysicalBehaviour PB in obj.GetComponentsInChildren<PhysicalBehaviour>(true)){
                    if (PB.rigidbody){
                        try{
                            PB.rigidbody.bodyType = OrigStatePB[PB];
                            PB.rigidbody.velocity = OrigVelo[PB];
                            PB.rigidbody.angularVelocity = OrigTorque[PB];
                        }catch{}
                    }
                    PB.gameObject.layer = OrigLayer[PB.gameObject];
                }
                foreach (Renderer PB in obj.GetComponentsInChildren<Renderer>(true)){
                    try{PB.enabled = OrigStateSR[PB];}
                    catch{}
                }
                foreach (Collider2D PB in obj.GetComponentsInChildren<Collider2D>(true)){
                    try{PB.enabled = OrigStateColl[PB];}
                    catch{}
                }
                RefreshDict();
                Present = true;
            }
        }
    }
}
