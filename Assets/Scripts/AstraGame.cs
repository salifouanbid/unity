using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class AstraGame : MonoBehaviour
{
    public enum Language { French, English }
    public Language language = Language.French;
    private AstraProfile[] profiles;
    private readonly string[] ids = { "moon", "mars", "101955-bennu", "europa", "titan" };
    private readonly Color[] bodyColors = { new Color(.48f,.48f,.48f), new Color(.55f,.18f,.08f), new Color(.20f,.15f,.10f), new Color(.72f,.86f,1f), new Color(.35f,.22f,.10f) };
    private GameObject world; private GameObject player; private Text hud; private Text help; private int bodyIndex; private float stamina = 100f; private Vector3 velocity;

    void Start() { LoadData(); BuildUI(); SelectBody(PlayerPrefs.GetInt("astra.body", 0)); }
    void Update() {
        if (Input.GetKeyDown(KeyCode.F1)) language = language == Language.French ? Language.English : Language.French;
        for (int i = 0; i < 5; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) SelectBody(i);
        if (Input.GetKeyDown(KeyCode.JoystickButton7)) language = language == Language.French ? Language.English : Language.French;
        if (Input.GetKeyDown(KeyCode.JoystickButton0)) SaveState();
        if (Input.GetKeyDown(KeyCode.JoystickButton1)) SelectBody((bodyIndex + 1) % 5);
        if (Input.GetKeyDown(KeyCode.JoystickButton2)) SelectBody((bodyIndex + 4) % 5);
        if (player == null) return;
        float speed = bodyIndex == 2 ? 7f : bodyIndex == 4 ? 3f : 5f;
        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1) input.Normalize();
        velocity = Vector3.Lerp(velocity, input * speed, Time.deltaTime * 8f);
        player.transform.position += velocity * Time.deltaTime;
        stamina = Mathf.Clamp(stamina - input.magnitude * Time.deltaTime * .7f, 0, 100);
        if (Input.GetKeyDown(KeyCode.F5)) SaveState();
        UpdateHud();
    }

    void LoadData() {
        string path = Path.Combine(Application.streamingAssetsPath, "Data/celestial_bodies.json");
        if (File.Exists(path)) profiles = JsonUtility.FromJson<AstraProfilesFile>(File.ReadAllText(path)).profiles;
        if (profiles == null || profiles.Length == 0) profiles = new AstraProfile[5];
    }

    void SelectBody(int index) {
        bodyIndex = Mathf.Clamp(index, 0, 4); PlayerPrefs.SetInt("astra.body", bodyIndex); PlayerPrefs.Save();
        if (world != null) Destroy(world); world = new GameObject("World_" + ids[bodyIndex]);
        BuildWorld();
        if (player == null) BuildPlayer(); else player.transform.position = new Vector3(0, 1.2f, -8);
        UpdateHud();
    }

    void BuildWorld() {
        RenderSettings.ambientLight = Color.Lerp(Color.gray, bodyColors[bodyIndex], .35f);
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.name = "Surface_" + ids[bodyIndex]; ground.transform.SetParent(world.transform); ground.transform.localScale = Vector3.one * 12f;
        ground.GetComponent<Renderer>().material.color = bodyColors[bodyIndex];
        Random.InitState(100 + bodyIndex);
        for (int i = 0; i < 30; i++) {
            GameObject rock = GameObject.CreatePrimitive(bodyIndex == 2 ? PrimitiveType.Sphere : PrimitiveType.Cube); rock.name = "ScientificLandmark"; rock.transform.SetParent(world.transform);
            rock.transform.position = new Vector3(Random.Range(-45f,45f), Random.Range(.15f,1.2f), Random.Range(-45f,45f));
            float s = Random.Range(.3f, 2.5f); rock.transform.localScale = new Vector3(s * 1.5f, s, s); rock.GetComponent<Renderer>().material.color = Color.Lerp(bodyColors[bodyIndex], Color.black, .25f);
        }
        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder); beacon.name = "SciencePoint"; beacon.transform.SetParent(world.transform); beacon.transform.position = new Vector3(8,1,8); beacon.transform.localScale = new Vector3(.25f,1.5f,.25f); beacon.GetComponent<Renderer>().material.color = Color.yellow;
    }

    void BuildPlayer() {
        player = GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name = "Explorer"; player.transform.position = new Vector3(0,1.2f,-8); player.transform.localScale = new Vector3(.7f,1.2f,.7f); player.GetComponent<Renderer>().material.color = Color.white;
        GameObject cam = new GameObject("PlayerCamera"); cam.transform.SetParent(player.transform); cam.transform.localPosition = new Vector3(0, 2.4f, -5.5f); cam.transform.localRotation = Quaternion.Euler(12,0,0); cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>();
    }

    void BuildUI() {
        GameObject canvasObj = new GameObject("ASTRA_HUD"); Canvas c = canvasObj.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; canvasObj.AddComponent<CanvasScaler>(); canvasObj.AddComponent<GraphicRaycaster>();
        hud = MakeText(canvasObj.transform, "HUD", new Vector2(20,-20), new Vector2(650,180), 20, Color.white); hud.alignment = TextAnchor.UpperLeft;
        help = MakeText(canvasObj.transform, "Help", new Vector2(20,20), new Vector2(900,40), 16, new Color(.7f,.9f,1f));
    }
    Text MakeText(Transform parent, string name, Vector2 pos, Vector2 size, int fontSize, Color color) { GameObject o = new GameObject(name); o.transform.SetParent(parent); RectTransform r = o.AddComponent<RectTransform>(); r.anchorMin = new Vector2(0,1); r.anchorMax = new Vector2(0,1); r.pivot = new Vector2(0,1); r.anchoredPosition = pos; r.sizeDelta = size; Text t = o.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = fontSize; t.color = color; return t; }
    void UpdateHud() { string body = ids[bodyIndex].ToUpper(); hud.text = "ASTRA // " + body + "\n" + (language == Language.French ? "ÉNERGIE" : "ENERGY") + "  " + stamina.ToString("0") + "%\n" + (language == Language.French ? "POINT SCIENTIFIQUE : BALISE JAUNE" : "SCIENCE POINT: YELLOW BEACON") + "\n" + (language == Language.French ? "Gravité / mobilité adaptée au profil NASA" : "Gravity / mobility adapted to NASA profile"); help.text = language == Language.French ? "WASD / stick gauche : déplacer   1-5 / LB-RB : astre   F1 / START : langue   A / F5 : sauvegarder" : "WASD / left stick: move   1-5 / LB-RB: body   F1 / START: language   A / F5: save"; }
    void SaveState() { PlayerPrefs.SetFloat("astra.stamina", stamina); PlayerPrefs.SetFloat("astra.x", player.transform.position.x); PlayerPrefs.SetFloat("astra.z", player.transform.position.z); PlayerPrefs.Save(); }
}
