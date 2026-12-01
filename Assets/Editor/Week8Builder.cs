// CSC391 Week 8 builder for Unity 6.x  (Asteroid Rush: game flow, audio, pooling)
// Put this file in Assets/Editor, then use the menu:
//   CSC391 > Week 8 > Build Starter Game (for students)   -> playable base, no menus/sound/pool yet
//   CSC391 > Week 8 > Build Finished Game (demo)           -> menus, pause, sound, pooling done
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class Week8Builder
{
    const string Flag = "Week8Builder.Pending";
    const string ModeKey = "Week8Builder.Finished";
    const string ScriptDir = "Assets/Week8/Scripts";
    const string PrefabDir = "Assets/Week8/Prefabs";
    const string AudioDir = "Assets/Week8/Audio";
    const string MatDir = "Assets/Week8/Materials";
    const string SceneDir = "Assets/Scenes";
    const string GamePath = "Assets/Scenes/Game.unity";
    const string MenuPath = "Assets/Scenes/MainMenu.unity";
    const string Ns = "CSC391.Week8.";
    const int Rate = 22050;

    static readonly string[] StarterTypes = { "ShipController", "Laser", "Asteroid", "AsteroidSpawner", "GameManager" };
    static readonly string[] FinalTypes = { "ShipController", "Laser", "Asteroid", "AsteroidSpawner", "GameManager", "MenuController" };

    static readonly Dictionary<string, string> Starter = new Dictionary<string, string>
    {
        { "Assets/Week8/Scripts/Laser.cs", @"using UnityEngine;

namespace CSC391.Week8
{
    public class Laser : MonoBehaviour
    {
        public float speed = 25f;

        void Update()
        {
            transform.Translate(0f, 0f, speed * Time.deltaTime, Space.World);
            if (transform.position.z > 12f)
            {
                Destroy(gameObject);
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/Asteroid.cs", @"using UnityEngine;

namespace CSC391.Week8
{
    public class Asteroid : MonoBehaviour
    {
        public float speed = 6f;
        public GameManager manager;

        void Update()
        {
            transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
            if (transform.position.z < -11f)
            {
                Destroy(gameObject);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(""Laser""))
            {
                manager.AddScore(1);
                Destroy(other.gameObject);
                Destroy(gameObject);
            }
            else if (other.CompareTag(""Player""))
            {
                manager.LoseLife();
                Destroy(gameObject);
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/ShipController.cs", @"using UnityEngine;
using UnityEngine.InputSystem;

namespace CSC391.Week8
{
    public class ShipController : MonoBehaviour
    {
        public float speed = 12f;
        public float limit = 12f;
        public float fireDelay = 0.25f;
        public GameObject laserPrefab;
        public Transform firePoint;
        public GameManager manager;

        float cooldown = 0f;

        void Update()
        {
            if (manager.gameOver)
            {
                return;
            }
            if (Keyboard.current == null)
            {
                return;
            }

            float x = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) { x = -1f; }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) { x = 1f; }

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + x * speed * Time.deltaTime, -limit, limit);
            transform.position = pos;

            cooldown = cooldown - Time.deltaTime;
            if (Keyboard.current.spaceKey.isPressed && cooldown <= 0f)
            {
                cooldown = fireDelay;
                Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/AsteroidSpawner.cs", @"using UnityEngine;

namespace CSC391.Week8
{
    public class AsteroidSpawner : MonoBehaviour
    {
        public GameObject asteroidPrefab;
        public GameManager manager;
        public float interval = 0.7f;
        public float limit = 12f;

        float timer = 0f;

        void Update()
        {
            if (manager.gameOver)
            {
                return;
            }
            timer = timer - Time.deltaTime;
            if (timer <= 0f)
            {
                timer = interval;
                Spawn();
            }
        }

        void Spawn()
        {
            Vector3 pos = new Vector3(Random.Range(-limit, limit), 0f, 11f);
            GameObject a = Instantiate(asteroidPrefab, pos, Quaternion.identity);
            Asteroid rock = a.GetComponent<Asteroid>();
            rock.manager = manager;
            rock.speed = Random.Range(4f, 8f);
        }
    }
}
" },
        { "Assets/Week8/Scripts/GameManager.cs", @"using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

namespace CSC391.Week8
{
    public class GameManager : MonoBehaviour
    {
        public int lives = 3;
        public TMP_Text scoreText;
        public TMP_Text livesText;
        public GameObject endPanel;
        public TMP_Text endText;
        public bool gameOver = false;

        int score = 0;

        void Start()
        {
            endPanel.SetActive(false);
            UpdateHud();
        }

        void Update()
        {
            if (gameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        public void AddScore(int points)
        {
            score = score + points;
            UpdateHud();
        }

        public void LoseLife()
        {
            lives = lives - 1;
            UpdateHud();
            if (lives <= 0)
            {
                EndGame(""GAME OVER"");
            }
        }

        void EndGame(string message)
        {
            if (gameOver)
            {
                return;
            }
            gameOver = true;
            endText.text = message + ""\nScore: "" + score;
            endPanel.SetActive(true);
        }

        void UpdateHud()
        {
            scoreText.text = ""Score: "" + score;
            livesText.text = ""Lives: "" + lives;
        }
    }
}
" },
    };

    static readonly Dictionary<string, string> Final = new Dictionary<string, string>
    {
        { "Assets/Week8/Scripts/Laser.cs", @"using UnityEngine;

namespace CSC391.Week8
{
    public class Laser : MonoBehaviour
    {
        public float speed = 25f;

        void Update()
        {
            transform.Translate(0f, 0f, speed * Time.deltaTime, Space.World);
            if (transform.position.z > 12f)
            {
                Destroy(gameObject);
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/Asteroid.cs", @"using UnityEngine;

namespace CSC391.Week8
{
    public class Asteroid : MonoBehaviour
    {
        public float speed = 6f;
        public GameManager manager;

        void Update()
        {
            transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
            if (transform.position.z < -11f)
            {
                gameObject.SetActive(false);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(""Laser""))
            {
                manager.AddScore(1);
                Destroy(other.gameObject);
                gameObject.SetActive(false);
            }
            else if (other.CompareTag(""Player""))
            {
                manager.LoseLife();
                gameObject.SetActive(false);
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/ShipController.cs", @"using UnityEngine;
using UnityEngine.InputSystem;

namespace CSC391.Week8
{
    public class ShipController : MonoBehaviour
    {
        public float speed = 12f;
        public float limit = 12f;
        public float fireDelay = 0.25f;
        public GameObject laserPrefab;
        public Transform firePoint;
        public GameManager manager;
        public AudioSource sfx;
        public AudioClip laserClip;

        float cooldown = 0f;

        void Update()
        {
            if (manager.gameOver || manager.paused)
            {
                return;
            }
            if (Keyboard.current == null)
            {
                return;
            }

            float x = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) { x = -1f; }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) { x = 1f; }

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + x * speed * Time.deltaTime, -limit, limit);
            transform.position = pos;

            cooldown = cooldown - Time.deltaTime;
            if (Keyboard.current.spaceKey.isPressed && cooldown <= 0f)
            {
                cooldown = fireDelay;
                Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
                if (sfx != null)
                {
                    sfx.PlayOneShot(laserClip);
                }
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/AsteroidSpawner.cs", @"using System.Collections.Generic;
using UnityEngine;

namespace CSC391.Week8
{
    public class AsteroidSpawner : MonoBehaviour
    {
        public GameObject asteroidPrefab;
        public GameManager manager;
        public float interval = 0.7f;
        public float limit = 12f;
        public int poolSize = 15;

        List<Asteroid> pool = new List<Asteroid>();
        float timer = 0f;

        void Start()
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject a = Instantiate(asteroidPrefab, transform);
                a.SetActive(false);
                Asteroid rock = a.GetComponent<Asteroid>();
                rock.manager = manager;
                pool.Add(rock);
            }
        }

        void Update()
        {
            if (manager.gameOver)
            {
                return;
            }
            timer = timer - Time.deltaTime;
            if (timer <= 0f)
            {
                timer = interval;
                Spawn();
            }
        }

        void Spawn()
        {
            foreach (Asteroid rock in pool)
            {
                if (!rock.gameObject.activeSelf)
                {
                    rock.transform.position = new Vector3(Random.Range(-limit, limit), 0f, 11f);
                    rock.speed = Random.Range(4f, 8f);
                    rock.gameObject.SetActive(true);
                    return;
                }
            }
        }
    }
}
" },
        { "Assets/Week8/Scripts/GameManager.cs", @"using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

namespace CSC391.Week8
{
    public class GameManager : MonoBehaviour
    {
        public int lives = 3;
        public TMP_Text scoreText;
        public TMP_Text livesText;
        public GameObject endPanel;
        public TMP_Text endText;
        public GameObject pausePanel;
        public AudioSource sfx;
        public AudioClip hitClip;
        public AudioClip hurtClip;
        public AudioClip loseClip;
        public bool gameOver = false;
        public bool paused = false;

        int score = 0;

        void Start()
        {
            Time.timeScale = 1f;
            endPanel.SetActive(false);
            pausePanel.SetActive(false);
            UpdateHud();
        }

        void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }
            if (gameOver)
            {
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    Restart();
                }
                return;
            }
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (paused)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }
        }

        public void Pause()
        {
            paused = true;
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
        }

        public void Resume()
        {
            paused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMenu()
        {
            SceneManager.LoadScene(""MainMenu"");
        }

        public void AddScore(int points)
        {
            score = score + points;
            Play(hitClip);
            UpdateHud();
        }

        public void LoseLife()
        {
            lives = lives - 1;
            Play(hurtClip);
            UpdateHud();
            if (lives <= 0)
            {
                EndGame(""GAME OVER"");
            }
        }

        void EndGame(string message)
        {
            if (gameOver)
            {
                return;
            }
            gameOver = true;
            Play(loseClip);
            endText.text = message + ""\nScore: "" + score;
            endPanel.SetActive(true);
        }

        void Play(AudioClip clip)
        {
            if (sfx != null && clip != null)
            {
                sfx.PlayOneShot(clip);
            }
        }

        void UpdateHud()
        {
            scoreText.text = ""Score: "" + score;
            livesText.text = ""Lives: "" + lives;
        }
    }
}
" },
        { "Assets/Week8/Scripts/MenuController.cs", @"using UnityEngine;
using UnityEngine.SceneManagement;

namespace CSC391.Week8
{
    public class MenuController : MonoBehaviour
    {
        void Start()
        {
            Time.timeScale = 1f;
        }

        public void PlayGame()
        {
            SceneManager.LoadScene(""Game"");
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
" },
    };

    static Shader _shader;
    static AudioClip _music, _laser, _boom, _hurt, _over;

    [MenuItem("CSC391/Week 8/Build Starter Game (for students)")]
    public static void BuildStarter() { Run(false); }

    [MenuItem("CSC391/Week 8/Build Finished Game (demo)")]
    public static void BuildFinished() { Run(true); }

    static void Run(bool finished)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
        {
            EditorUtility.DisplayDialog("Week 8", "Stop Play mode and wait for compiling to finish, then try again.", "OK");
            return;
        }
        if (!TmpReady()) return;
        if (File.Exists(GamePath) &&
            !EditorUtility.DisplayDialog("Week 8", "Assets/Scenes/Game.unity already exists. Replace it?", "Replace", "Cancel"))
        {
            return;
        }
        foreach (string d in new[] { ScriptDir, PrefabDir, AudioDir, MatDir, SceneDir }) EnsureFolder(d);

        bool changed = false;
        foreach (KeyValuePair<string, string> kv in finished ? Final : Starter)
        {
            if (!File.Exists(kv.Key) || File.ReadAllText(kv.Key) != kv.Value)
            {
                File.WriteAllText(kv.Key, kv.Value);
                changed = true;
            }
        }
        AssetDatabase.Refresh();
        SessionState.SetBool(ModeKey, finished);
        if (changed || !AllReady(finished))
        {
            SessionState.SetBool(Flag, true);
            Debug.Log("Week 8: scripts written. Waiting for Unity to compile them, then the scene is built automatically.");
        }
        else
        {
            Build(finished);
        }
    }

    [DidReloadScripts]
    static void AfterReload()
    {
        if (!SessionState.GetBool(Flag, false)) return;
        bool finished = SessionState.GetBool(ModeKey, false);
        if (AllReady(finished))
        {
            SessionState.SetBool(Flag, false);
            EditorApplication.delayCall += () => Build(finished);
        }
    }

    static bool AllReady(bool finished)
    {
        foreach (string n in finished ? FinalTypes : StarterTypes)
        {
            if (FindType(Ns + n) == null) return false;
        }
        return true;
    }

    // ---------------------------------------------------------------- audio

    static AudioClip MakeClip(string name, float[] s)
    {
        string path = AudioDir + "/" + name + ".wav";
        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter w = new BinaryWriter(ms))
        {
            int dataLen = s.Length * 2;
            w.Write(new char[] { 'R', 'I', 'F', 'F' });
            w.Write(36 + dataLen);
            w.Write(new char[] { 'W', 'A', 'V', 'E' });
            w.Write(new char[] { 'f', 'm', 't', ' ' });
            w.Write(16);
            w.Write((short)1);
            w.Write((short)1);
            w.Write(Rate);
            w.Write(Rate * 2);
            w.Write((short)2);
            w.Write((short)16);
            w.Write(new char[] { 'd', 'a', 't', 'a' });
            w.Write(dataLen);
            foreach (float f in s) w.Write((short)(Mathf.Clamp(f, -1f, 1f) * 32000f));
            w.Flush();
            File.WriteAllBytes(path, ms.ToArray());
        }
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    static void MakeAudio()
    {
        float tau = Mathf.PI * 2f;

        int n = (int)(0.2f * Rate);
        float[] laser = new float[n];
        float ph = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;
            ph += tau * Mathf.Lerp(1400f, 350f, t) / Rate;
            laser[i] = Mathf.Sign(Mathf.Sin(ph)) * 0.25f * (1f - t);
        }

        n = (int)(0.45f * Rate);
        float[] boom = new float[n];
        System.Random rng = new System.Random(3);
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;
            boom[i] = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Pow(1f - t, 2f) * 0.7f;
        }

        n = (int)(0.3f * Rate);
        float[] hurt = new float[n];
        ph = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;
            ph += Mathf.Lerp(220f, 90f, t) / Rate;
            hurt[i] = ((ph % 1f) * 2f - 1f) * 0.3f * (1f - t);
        }

        float[] notes = { 392f, 294f, 196f };
        int per = (int)(0.28f * Rate);
        float[] over = new float[per * notes.Length];
        for (int k = 0; k < notes.Length; k++)
        {
            for (int i = 0; i < per; i++)
            {
                float t = i / (float)per;
                over[k * per + i] = Mathf.Sin(tau * notes[k] * i / Rate) * 0.35f * (1f - t);
            }
        }

        float[] arp = { 220f, 262f, 330f, 392f, 330f, 262f };
        int total = 8 * Rate;
        int step = Rate / 4;
        float[] music = new float[total];
        for (int i = 0; i < total; i++)
        {
            int idx = (i / step) % arp.Length;
            float local = (i % step) / (float)step;
            float f = arp[idx];
            float tt = i / (float)Rate;
            float lead = (Mathf.Sin(tau * f * tt) * 0.5f + Mathf.Sin(tau * f * 2f * tt) * 0.15f) * (1f - local) * 0.5f;
            float bass = Mathf.Sin(tau * 110f * tt) * 0.12f;
            music[i] = lead + bass;
        }

        _laser = MakeClip("Laser", laser);
        _boom = MakeClip("Explosion", boom);
        _hurt = MakeClip("Hurt", hurt);
        _over = MakeClip("GameOver", over);
        _music = MakeClip("Music", music);
    }

    // ---------------------------------------------------------------- build

    static void Build(bool finished)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        MakeAudio();
        BuildGameScene(finished);
        if (finished) BuildMenuScene();

        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        if (finished) list.Add(new EditorBuildSettingsScene(MenuPath, true));
        list.Add(new EditorBuildSettingsScene(GamePath, true));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(finished ? MenuPath : GamePath);
        Debug.Log("Week 8: " + (finished ? "finished game (MainMenu + Game)" : "starter game (Game)") + " built. Press Play.");
    }

    static void BuildGameScene(bool finished)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        AddTag("Laser");
        AddTag("Asteroid");

        Material shipMat = MakeMat("Ship", new Color(0.25f, 0.55f, 1f));
        Material laserMat = MakeMat("Laser", new Color(1f, 0.9f, 0.2f));
        Material rockMat = MakeMat("Rock", new Color(0.55f, 0.5f, 0.45f));
        Material starMat = MakeMat("Star", Color.white);

        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.transform.position = new Vector3(0f, 15f, 0f);
        cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.09f);

        // prefabs
        GameObject laser = Prim(PrimitiveType.Cube, "Laser", Vector3.zero, new Vector3(0.2f, 0.2f, 1f), laserMat, null);
        laser.GetComponent<BoxCollider>().isTrigger = true;
        MakeKinematic(laser);
        laser.tag = "Laser";
        laser.AddComponent(T("Laser"));
        GameObject laserPrefab = PrefabUtility.SaveAsPrefabAsset(laser, PrefabDir + "/Laser.prefab");
        Object.DestroyImmediate(laser);

        GameObject rock = Prim(PrimitiveType.Sphere, "Asteroid", Vector3.zero, new Vector3(1.6f, 1.6f, 1.6f), rockMat, null);
        rock.GetComponent<SphereCollider>().isTrigger = true;
        MakeKinematic(rock);
        rock.tag = "Asteroid";
        rock.AddComponent(T("Asteroid"));
        GameObject rockPrefab = PrefabUtility.SaveAsPrefabAsset(rock, PrefabDir + "/Asteroid.prefab");
        Object.DestroyImmediate(rock);

        // stars (decoration)
        GameObject stars = new GameObject("Stars");
        System.Random rng = new System.Random(11);
        for (int i = 0; i < 40; i++)
        {
            Vector3 p = new Vector3((float)(rng.NextDouble() * 36 - 18), -2f, (float)(rng.NextDouble() * 20 - 10));
            GameObject s = Prim(PrimitiveType.Sphere, "Star", p, Vector3.one * 0.12f, starMat, stars.transform);
            Object.DestroyImmediate(s.GetComponent<SphereCollider>());
        }

        // ship
        GameObject ship = Prim(PrimitiveType.Cube, "Ship", new Vector3(0f, 0f, -8f), new Vector3(1.6f, 0.5f, 2f), shipMat, null);
        ship.GetComponent<BoxCollider>().isTrigger = true;
        MakeKinematic(ship);
        ship.tag = "Player";
        GameObject fp = new GameObject("FirePoint");
        fp.transform.SetParent(ship.transform, false);
        fp.transform.localPosition = new Vector3(0f, 0f, 0.65f);
        Component shipCtrl = ship.AddComponent(T("ShipController"));

        GameObject spawnerGO = new GameObject("AsteroidSpawner");
        Component spawner = spawnerGO.AddComponent(T("AsteroidSpawner"));
        GameObject gmGO = new GameObject("GameManager");
        Component gm = gmGO.AddComponent(T("GameManager"));

        // UI
        GameObject canvasGO = MakeCanvas();
        TextMeshProUGUI scoreText = MakeText(canvasGO.transform, "ScoreText", "Score: 0", 64, TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -30), new Vector2(700, 100));
        TextMeshProUGUI livesText = MakeText(canvasGO.transform, "LivesText", "Lives: 3", 64, TextAlignmentOptions.Right, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -30), new Vector2(700, 100));

        GameObject endPanel = MakePanel(canvasGO.transform, "EndPanel");
        TextMeshProUGUI endText = MakeText(endPanel.transform, "EndText", "GAME OVER", 80, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(1400, 300));

        SetObj(shipCtrl, "laserPrefab", laserPrefab);
        SetObj(shipCtrl, "firePoint", fp.transform);
        SetObj(shipCtrl, "manager", gm);
        SetObj(spawner, "asteroidPrefab", rockPrefab);
        SetObj(spawner, "manager", gm);
        SetObj(gm, "scoreText", scoreText);
        SetObj(gm, "livesText", livesText);
        SetObj(gm, "endPanel", endPanel);
        SetObj(gm, "endText", endText);

        if (finished)
        {
            GameObject pausePanel = MakePanel(canvasGO.transform, "PausePanel");
            MakeText(pausePanel.transform, "PausedText", "PAUSED", 90, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(1400, 200));
            Button resume = MakeButton(pausePanel.transform, "ResumeButton", "Resume", new Vector2(0, 0));
            Button pauseMenu = MakeButton(pausePanel.transform, "MenuButton", "Menu", new Vector2(0, -110));
            Button restart = MakeButton(endPanel.transform, "RestartButton", "Restart", new Vector2(0, -20));
            Button endMenu = MakeButton(endPanel.transform, "MenuButton", "Menu", new Vector2(0, -130));
            Wire(resume, gm, "Resume");
            Wire(pauseMenu, gm, "GoToMenu");
            Wire(restart, gm, "Restart");
            Wire(endMenu, gm, "GoToMenu");

            AudioSource sfx = gmGO.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            GameObject musicGO = new GameObject("Music");
            AudioSource music = musicGO.AddComponent<AudioSource>();
            music.clip = _music;
            music.loop = true;
            music.volume = 0.35f;
            music.playOnAwake = true;

            SetObj(gm, "pausePanel", pausePanel);
            SetObj(gm, "sfx", sfx);
            SetObj(gm, "hitClip", _boom);
            SetObj(gm, "hurtClip", _hurt);
            SetObj(gm, "loseClip", _over);
            SetObj(shipCtrl, "sfx", sfx);
            SetObj(shipCtrl, "laserClip", _laser);
        }

        EditorSceneManager.SaveScene(scene, GamePath);
    }

    static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.09f);

        GameObject canvasGO = MakeCanvas();
        MakeText(canvasGO.transform, "Title", "ASTEROID RUSH", 120, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 280), new Vector2(1600, 200));
        MakeText(canvasGO.transform, "Hint", "A / D move   Space fire   Esc pause", 40, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(1600, 80));
        Button play = MakeButton(canvasGO.transform, "PlayButton", "Play", new Vector2(0, 0));
        Button quit = MakeButton(canvasGO.transform, "QuitButton", "Quit", new Vector2(0, -120));

        GameObject mcGO = new GameObject("MenuController");
        Component mc = mcGO.AddComponent(T("MenuController"));
        Wire(play, mc, "PlayGame");
        Wire(quit, mc, "QuitGame");
        EditorSceneManager.SaveScene(scene, MenuPath);
    }

    // ---------------------------------------------------------------- UI helpers

    static GameObject MakeCanvas()
    {
        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = LayerMask.NameToLayer("UI");
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        GameObject es = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
        Type module = FindType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
        if (module != null) es.AddComponent(module);
        else es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        return canvasGO;
    }

    static GameObject MakePanel(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.67f);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string text, float size, TextAlignmentOptions align, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 box)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.fontStyle = FontStyles.Bold;
        return t;
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(360, 90);
        Image img = go.GetComponent<Image>();
        img.color = new Color(0.2f, 0.4f, 0.85f);
        Button b = go.GetComponent<Button>();
        b.targetGraphic = img;
        MakeText(go.transform, "Label", label, 44, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 90));
        return b;
    }

    static void Wire(Button b, Component target, string method)
    {
        MethodInfo mi = target.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
        if (mi == null)
        {
            Debug.LogWarning("Week 8: method " + method + " not found on " + target.GetType().Name);
            return;
        }
        UnityAction call = (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), target, mi);
        UnityEventTools.AddVoidPersistentListener(b.onClick, call);
    }

    // ---------------------------------------------------------------- general helpers

    static void AddTag(string tag)
    {
        foreach (string t in UnityEditorInternal.InternalEditorUtility.tags)
        {
            if (t == tag) return;
        }
        UnityEditorInternal.InternalEditorUtility.AddTag(tag);
    }

    static void MakeKinematic(GameObject g)
    {
        Rigidbody rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    static GameObject Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    static Shader DefaultShader()
    {
        if (_shader == null)
        {
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _shader = tmp.GetComponent<Renderer>().sharedMaterial.shader;
            Object.DestroyImmediate(tmp);
        }
        return _shader;
    }

    static Material MakeMat(string name, Color c)
    {
        Material m = new Material(DefaultShader());
        m.color = c;
        string path = MatDir + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return AssetDatabase.LoadAssetAtPath<Material>(path);
    }

    static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    static bool TmpReady()
    {
        if (TMP_Settings.instance != null) return true;
        EditorUtility.DisplayDialog("Week 8",
            "TextMeshPro Essentials are missing.\n\nChoose Window > TextMeshPro > Import TMP Essential Resources, wait for the import, then run this menu again.",
            "OK");
        return false;
    }

    static Type T(string name) { return FindType(Ns + name); }

    static Type FindType(string fullName)
    {
        foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type t = a.GetType(fullName, false);
            if (t != null) return t;
        }
        return null;
    }

    static void SetObj(Component c, string field, Object value)
    {
        SerializedObject so = new SerializedObject(c);
        SerializedProperty p = so.FindProperty(field);
        if (p == null)
        {
            Debug.LogWarning("Week 8: field '" + field + "' not found on " + c.GetType().Name);
            return;
        }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
