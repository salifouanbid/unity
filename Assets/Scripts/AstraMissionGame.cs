using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class AstraMissionGame : MonoBehaviour
{
    private enum MissionState { Briefing, Exploring, Report }
    private MissionState state = MissionState.Briefing;
    private readonly string[] ids = { "moon", "mars", "101955-bennu", "europa", "titan" };
    private readonly string[] namesFr = { "Lune", "Mars", "101955 Bennu", "Europe", "Titan" };
    private readonly string[] namesEn = { "Moon", "Mars", "101955 Bennu", "Europa", "Titan" };
    private readonly Color[] bodyColors = { new Color(.48f,.48f,.48f), new Color(.55f,.18f,.08f), new Color(.20f,.15f,.10f), new Color(.72f,.86f,1f), new Color(.35f,.22f,.10f) };
    private readonly string[] bodyRulesFr = { "Faible gravité • poussière • ombres thermiques", "Poussière • pentes • usure du rover", "Microgravité • ancrage • régolithe instable", "Glace • fractures • radiation", "Froid extrême • brume • dunes organiques" };
    private readonly string[] bodyRulesEn = { "Low gravity • dust • thermal shadows", "Dust • slopes • rover wear", "Microgravity • anchoring • loose regolith", "Ice • fractures • radiation", "Extreme cold • haze • organic dunes" };

    private int bodyIndex;
    private GameObject world;
    private GameObject player;
    private GameObject extraction;
    private readonly List<GameObject> sciencePoints = new List<GameObject>();
    private Text titleText, hudText, promptText, reportText;
    private MissionState previousState;
    private float energy = 100f, oxygen = 100f, missionTime = 0f;
    private int scanned, score;
    private bool loadedData;

    private float MovementSpeed { get { return bodyIndex == 2 ? 7f : bodyIndex == 4 ? 3.4f : bodyIndex == 1 ? 4.2f : 5f; } }
    private bool IsFrench { get { return PlayerPrefs.GetInt("astra.language", 0) == 0; } }

    private void Start()
    {
        LoadScientificData();
        BuildInterface();
        SelectBody(PlayerPrefs.GetInt("astra.body", 0));
        SetState(MissionState.Briefing);
    }

    private void Update()
    {
        HandleGlobalInput();
        if (state == MissionState.Briefing) UpdateBriefing();
        if (state == MissionState.Exploring) UpdateExploration();
        if (state == MissionState.Report) UpdateReport();
        UpdateInterface();
    }

    private void HandleGlobalInput()
    {
        if (Input.GetKeyDown(KeyCode.F1) || Input.GetKeyDown(KeyCode.JoystickButton7))
        {
            PlayerPrefs.SetInt("astra.language", IsFrench ? 1 : 0); PlayerPrefs.Save();
        }
        if (state == MissionState.Briefing)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.JoystickButton4)) SelectBody(bodyIndex + 4);
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.JoystickButton5)) SelectBody(bodyIndex + 1);
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.JoystickButton0)) StartMission();
        }
        else if (state == MissionState.Report && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0)))
        {
            SelectBody(bodyIndex); SetState(MissionState.Briefing);
        }
    }

    private void UpdateBriefing() { }

    private void UpdateExploration()
    {
        missionTime += Time.deltaTime;
        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f) input.Normalize();
        float terrainFactor = bodyIndex == 3 ? .75f : bodyIndex == 2 ? 1.15f : 1f;
        player.transform.position += input * MovementSpeed * terrainFactor * Time.deltaTime;
        player.transform.position = new Vector3(Mathf.Clamp(player.transform.position.x, -48f, 48f), 1.2f, Mathf.Clamp(player.transform.position.z, -48f, 48f));
        energy = Mathf.Max(0f, energy - input.magnitude * Time.deltaTime * (bodyIndex == 2 ? .45f : 1f));
        oxygen = Mathf.Max(0f, oxygen - Time.deltaTime * (bodyIndex == 4 ? .18f : .10f));
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.JoystickButton0)) TryInteract();
        if (energy <= 0f || oxygen <= 0f || missionTime > 900f) FinishMission(false);
    }

    private void UpdateReport() { }

    private void TryInteract()
    {
        GameObject closest = null; float distance = 999f;
        foreach (GameObject point in sciencePoints)
        {
            if (point == null || !point.activeSelf) continue;
            float d = Vector3.Distance(player.transform.position, point.transform.position);
            if (d < distance) { distance = d; closest = point; }
        }
        if (closest != null && distance < 3.6f)
        {
            closest.SetActive(false); scanned++; score += 100; energy = Mathf.Max(0f, energy - 4f); return;
        }
        if (scanned >= sciencePoints.Count && Vector3.Distance(player.transform.position, extraction.transform.position) < 5f) FinishMission(true);
    }

    private void StartMission()
    {
        energy = 100f; oxygen = 100f; missionTime = 0f; scanned = 0; score = 0;
        player.transform.position = new Vector3(0f, 1.2f, -18f);
        foreach (GameObject p in sciencePoints) if (p != null) p.SetActive(true);
        SetState(MissionState.Exploring);
    }

    private void FinishMission(bool successful)
    {
        if (successful) score += Mathf.RoundToInt(energy + oxygen + Mathf.Max(0f, 300f - missionTime) * .2f);
        else score = Mathf.Max(0, score - 50);
        PlayerPrefs.SetInt("astra.lastScore", score); PlayerPrefs.Save(); SetState(MissionState.Report);
    }

    private void SetState(MissionState next)
    {
        previousState = state; state = next;
        if (next == MissionState.Report) reportText.gameObject.SetActive(true); else reportText.gameObject.SetActive(false);
    }

    private void SelectBody(int index)
    {
        bodyIndex = (index % ids.Length + ids.Length) % ids.Length;
        PlayerPrefs.SetInt("astra.body", bodyIndex); PlayerPrefs.Save();
        if (world != null) Destroy(world);
        world = new GameObject("Surface_" + ids[bodyIndex]); sciencePoints.Clear();
        BuildWorld();
        if (player == null) BuildPlayer(); else player.transform.position = new Vector3(0f, 1.2f, -18f);
    }

    private void BuildWorld()
    {
        RenderSettings.ambientLight = Color.Lerp(Color.gray, bodyColors[bodyIndex], .35f);
        RenderSettings.fog = true; RenderSettings.fogColor = Color.Lerp(bodyColors[bodyIndex], Color.black, .7f); RenderSettings.fogDensity = bodyIndex == 4 ? .025f : .008f;
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.name = "Surface"; ground.transform.SetParent(world.transform); ground.transform.localScale = Vector3.one * 12f; ground.GetComponent<Renderer>().material.color = bodyColors[bodyIndex];
        Random.InitState(500 + bodyIndex);
        for (int i = 0; i < 36; i++)
        {
            GameObject rock = GameObject.CreatePrimitive(bodyIndex == 2 ? PrimitiveType.Sphere : PrimitiveType.Cube); rock.name = "TerrainFeature"; rock.transform.SetParent(world.transform);
            rock.transform.position = new Vector3(UnityEngine.Random.Range(-45f,45f), UnityEngine.Random.Range(.15f,1.3f), UnityEngine.Random.Range(-45f,45f));
            float s = UnityEngine.Random.Range(.35f,2.8f); rock.transform.localScale = new Vector3(s * 1.6f, s, s); rock.GetComponent<Renderer>().material.color = Color.Lerp(bodyColors[bodyIndex], Color.black, .25f);
        }
        Vector3[] points = { new Vector3(-18f,1.2f,-4f), new Vector3(14f,1.2f,10f), new Vector3(-10f,1.2f,30f) };
        for (int i = 0; i < points.Length; i++)
        {
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder); beacon.name = "SciencePoint_" + (i + 1); beacon.transform.SetParent(world.transform); beacon.transform.position = points[i]; beacon.transform.localScale = new Vector3(.35f,1.6f,.35f); beacon.GetComponent<Renderer>().material.color = Color.yellow; sciencePoints.Add(beacon);
        }
        extraction = GameObject.CreatePrimitive(PrimitiveType.Cube); extraction.name = "ExtractionZone"; extraction.transform.SetParent(world.transform); extraction.transform.position = new Vector3(0f,.15f,-18f); extraction.transform.localScale = new Vector3(5f,.15f,5f); extraction.GetComponent<Renderer>().material.color = Color.green;
    }

    private void BuildPlayer()
    {
        player = GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name = "Explorer"; player.transform.position = new Vector3(0f,1.2f,-18f); player.transform.localScale = new Vector3(.7f,1.2f,.7f); player.GetComponent<Renderer>().material.color = Color.white;
        GameObject cameraObject = new GameObject("PlayerCamera"); cameraObject.transform.SetParent(player.transform); cameraObject.transform.localPosition = new Vector3(0f,3.2f,-7f); cameraObject.transform.localRotation = Quaternion.Euler(16f,0f,0f); cameraObject.AddComponent<Camera>(); cameraObject.AddComponent<AudioListener>();
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject("ASTRA_Interface"); Canvas canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvasObject.AddComponent<CanvasScaler>(); canvasObject.AddComponent<GraphicRaycaster>();
        titleText = MakeText(canvasObject.transform, "Title", new Vector2(30f,-25f), new Vector2(1000f,80f), 30, new Color(.4f,.9f,1f));
        hudText = MakeText(canvasObject.transform, "HUD", new Vector2(30f,-105f), new Vector2(900f,240f), 20, Color.white);
        promptText = MakeText(canvasObject.transform, "Prompt", new Vector2(30f,28f), new Vector2(1200f,75f), 18, new Color(1f,.8f,.35f));
        reportText = MakeText(canvasObject.transform, "Report", new Vector2(120f,-180f), new Vector2(1000f,500f), 24, Color.white); reportText.alignment = TextAnchor.MiddleCenter;
    }

    private Text MakeText(Transform parent, string objectName, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        GameObject o = new GameObject(objectName); o.transform.SetParent(parent); RectTransform rect = o.AddComponent<RectTransform>(); rect.anchorMin = new Vector2(0f,1f); rect.anchorMax = new Vector2(0f,1f); rect.pivot = new Vector2(0f,1f); rect.anchoredPosition = position; rect.sizeDelta = size;
        Text text = o.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize = fontSize; text.color = color; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow; return text;
    }

    private void UpdateInterface()
    {
        string body = IsFrench ? namesFr[bodyIndex] : namesEn[bodyIndex];
        titleText.text = "ASTRA // " + body.ToUpper();
        if (state == MissionState.Briefing)
        {
            hudText.text = IsFrench ? "BRIEFING DE MISSION\n\n" + bodyRulesFr[bodyIndex] + "\n\nObjectif : analyser 3 points scientifiques puis revenir à la zone verte." : "MISSION BRIEFING\n\n" + bodyRulesEn[bodyIndex] + "\n\nObjective: scan 3 science points, then return to the green extraction zone.";
            promptText.text = IsFrench ? "← / → ou LB / RB : choisir l’astre    ESPACE ou A : commencer    F1 ou START : langue" : "← / → or LB / RB: choose body    SPACE or A: start    F1 or START: language";
        }
        else if (state == MissionState.Exploring)
        {
            int remaining = sciencePoints.Count - scanned;
            hudText.text = "MISSION ACTIVE // " + body.ToUpper() + "\n" + (IsFrench ? "ÉNERGIE" : "ENERGY") + ": " + energy.ToString("0") + "%    " + (IsFrench ? "OXYGÈNE" : "OXYGEN") + ": " + oxygen.ToString("0") + "%\n" + (IsFrench ? "ANALYSES" : "SCANS") + ": " + scanned + "/" + sciencePoints.Count + "    " + (IsFrench ? "TEMPS" : "TIME") + ": " + missionTime.ToString("0") + " s";
            promptText.text = remaining > 0 ? (IsFrench ? "WASD / stick gauche : se déplacer    E / A : analyser une balise jaune    F1 / START : langue" : "WASD / left stick: move    E / A: scan a yellow beacon    F1 / START: language") : (IsFrench ? "Toutes les analyses sont terminées. Reviens sur la zone verte et appuie sur E ou A." : "All scans complete. Return to the green zone and press E or A.");
        }
        else
        {
            hudText.text = "";
            promptText.text = IsFrench ? "ESPACE ou A : recommencer la mission    F1 ou START : langue" : "SPACE or A: restart mission    F1 or START: language";
            bool success = scanned >= sciencePoints.Count && energy > 0f && oxygen > 0f;
            reportText.text = IsFrench ? "RAPPORT DE MISSION\n\n" + (success ? "MISSION RÉUSSIE" : "MISSION INCOMPLÈTE") + "\n\nAstres : " + body + "\nAnalyses : " + scanned + "/" + sciencePoints.Count + "\nScore scientifique : " + score + "\nÉnergie restante : " + energy.ToString("0") + "%\nOxygène restant : " + oxygen.ToString("0") + "%" : "MISSION REPORT\n\n" + (success ? "MISSION SUCCESS" : "MISSION INCOMPLETE") + "\n\nBody: " + body + "\nScans: " + scanned + "/" + sciencePoints.Count + "\nScience score: " + score + "\nEnergy remaining: " + energy.ToString("0") + "%\nOxygen remaining: " + oxygen.ToString("0") + "%";
        }
    }

    private void LoadScientificData()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Data/celestial_bodies.json");
        loadedData = File.Exists(path);
    }
}
