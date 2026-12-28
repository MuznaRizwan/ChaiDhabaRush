using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>
/// Plays the level by itself, for checking the balance and making the recording.
/// It sends real mouse and touch events, so the game's own input code is tested too.
/// Editor only: it is not part of the game build.
/// </summary>
[InitializeOnLoad]
public static class AutoPlay
{
    private const string ModeKey = "AutoPlay.Mode";

    private struct Plan
    {
        public string Input;
        public float SecondsPerTap;
        public Plan(string input, float secondsPerTap) { Input = input; SecondsPerTap = secondsPerTap; }
    }

    // Quick, average and slow players, half with the mouse and half with touch.
    private static readonly Plan[] TenPlays =
    {
        new Plan("mouse", 0.5f), new Plan("touch", 0.5f), new Plan("mouse", 0.7f), new Plan("touch", 0.7f),
        new Plan("mouse", 0.9f), new Plan("touch", 0.9f), new Plan("mouse", 1.2f), new Plan("touch", 1.2f),
        new Plan("mouse", 1.8f), new Plan("touch", 1.8f)
    };
    private static readonly Plan[] RecordingPlays = { new Plan("mouse", 3.2f), new Plan("mouse", 0.75f) };

    private static GameManager game;
    private static Camera cam;
    private static Mouse mouse;
    private static Touchscreen touchscreen;
    private static Plan[] plans;
    private static List<string> report;
    private static int run, lastFrame, frameCount, touchId;
    private static int tapPhase, taps;
    private static float wait, idle;
    private static Vector2 pointer, target;
    private static bool recording, runWritten;
    private static RenderTexture screen;
    private static Texture2D readback;
    private static FileStream audioFile;
    private static Transform cursor;

    static AutoPlay()
    {
        if (SessionState.GetString(ModeKey, "") != "") EditorApplication.update += Tick;
    }

    [MenuItem("Chai Dhaba Rush/Auto-play ten rounds")]
    public static void TenRounds() => Begin("ten");

    [MenuItem("Chai Dhaba Rush/Make recording frames")]
    public static void Record() => Begin("record");

    private static void Begin(string mode)
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Dhaba.unity");
        SessionState.SetString(ModeKey, mode);
        EditorApplication.EnterPlaymode();
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying) return;
        if (game == null) { Setup(); return; }
        if (Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;

        if (recording) CaptureFrame();
        PlayFrame(Time.deltaTime);
    }

    private static void Setup()
    {
        game = Object.FindAnyObjectByType<GameManager>();
        if (game == null) return;

        recording = SessionState.GetString(ModeKey, "") == "record";
        plans = recording ? RecordingPlays : TenPlays;
        Time.captureFramerate = 30;
        Random.InitState(recording ? 7 : 2026);
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        mouse = InputSystem.AddDevice<Mouse>("AutoPlayMouse");
        touchscreen = InputSystem.AddDevice<Touchscreen>("AutoPlayTouch");

        cam = Camera.main;
        screen = new RenderTexture(1280, 720, 24) { antiAliasing = 4 };
        cam.targetTexture = screen;
        pointer = target = new Vector2(640, 200);
        report = new List<string> { "run,input,seconds_per_tap,result,money,served,annoyed,taps,seconds_played,seconds_with_nothing_to_do" };
        wait = 1.5f;

        if (recording)
        {
            Directory.CreateDirectory("Recordings/frames");
            audioFile = File.Create("Recordings/audio.f32");
            readback = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            AudioRenderer.Start();
            cam.enabled = false; // CaptureFrame draws each frame itself.
            var dot = new GameObject("RecordingCursor").AddComponent<SpriteRenderer>();
            dot.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Circle.png");
            dot.color = new Color(1f, 1f, 1f, 0.75f);
            dot.sortingOrder = 1000;
            cursor = dot.transform;
        }
    }

    private static void PlayFrame(float dt)
    {
        // A tap is a press on one frame and a release two frames later.
        if (tapPhase > 0)
        {
            tapPhase--;
            if (tapPhase == 0) SendPress(false);
            return;
        }

        if (game.IsPlaying && NextTarget() == null) idle += dt;
        wait -= dt;
        if (recording) MoveCursor();
        if (wait > 0f) return;

        bool levelEnded = game.State is GameManager.GameState.Won or GameManager.GameState.Lost;
        if (levelEnded && !runWritten)
        {
            // Stay on the result screen for a moment before pressing Play again.
            WriteRun();
            wait = 2.5f;
            return;
        }
        if (levelEnded && run + 1 >= plans.Length)
        {
            Finish();
            return;
        }

        Component next = NextTarget();
        if (next == null) return;

        pointer = ScreenPoint(next);
        if (levelEnded)
        {
            run++;
            runWritten = false;
        }
        SendPress(true);
        tapPhase = 2;
        taps++;
        wait = plans[run].SecondsPerTap * Random.Range(0.75f, 1.25f);
    }

    /// <summary>What a sensible player would tap next, or null when there is nothing useful to do.</summary>
    private static Component NextTarget()
    {
        if (!game.IsPlaying) return Object.FindAnyObjectByType<TapButton>();

        List<Seat> waiting = game.Seats.Where(s => s.Customer != null && s.Customer.IsWaiting)
            .OrderBy(s => s.Customer.PatienceFraction).ToList();

        Seat canServe = waiting.FirstOrDefault(s => game.Tray.Count(s.Customer.Order) > 0);
        if (canServe != null) return canServe;

        foreach (Seat seat in waiting)
        {
            MenuItemData order = seat.Customer.Order;
            CookingStation station = game.Stations.First(s => s.Item == order);
            if (station.State == CookingStation.StationState.Idle) return station;
            if (station.State == CookingStation.StationState.Ready)
            {
                return game.Tray.HasSpace ? station : game.Tray.Slots.First(slot => slot.Item != order);
            }
        }
        return null;
    }

    private static Vector2 ScreenPoint(Component target)
    {
        Collider2D area = target.GetComponent<Collider2D>();
        return cam.WorldToScreenPoint(area.bounds.center);
    }

    private static void SendPress(bool down)
    {
        if (plans[run].Input == "mouse")
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pointer }.WithButton(MouseButton.Left, down));
        }
        else
        {
            if (down) touchId++;
            InputSystem.QueueStateEvent(touchscreen, new TouchState
            {
                touchId = touchId,
                position = pointer,
                phase = down ? UnityEngine.InputSystem.TouchPhase.Began : UnityEngine.InputSystem.TouchPhase.Ended
            });
        }
    }

    private static void WriteRun()
    {
        Plan plan = plans[run];
        report.Add($"{run + 1},{plan.Input},{plan.SecondsPerTap},{game.State},{game.Money},{game.Served},{game.Annoyed}," +
                   $"{taps},{game.Level.durationSeconds - game.TimeLeft:0},{idle:0}");
        taps = 0;
        idle = 0f;
        runWritten = true;
    }

    private static void Finish()
    {
        Directory.CreateDirectory("Recordings");
        File.WriteAllLines(recording ? "Recordings/recorded-plays.csv" : "Recordings/ten-plays.csv", report);
        Debug.Log("AUTOPLAY DONE\n" + string.Join("\n", report));
        if (recording)
        {
            AudioRenderer.Stop();
            audioFile.Dispose();
        }
        SessionState.EraseString(ModeKey);
        EditorApplication.update -= Tick;
        if (Application.isBatchMode) EditorApplication.Exit(0);
        else EditorApplication.ExitPlaymode();
    }

    private static void MoveCursor()
    {
        Component next = NextTarget();
        if (next != null) target = ScreenPoint(next);
        pointer = Vector2.Lerp(pointer, target, 0.25f);
        Vector3 world = cam.ScreenToWorldPoint(pointer);
        cursor.position = new Vector3(world.x, world.y, -5f);
        cursor.localScale = Vector3.one * 0.3f;
    }

    private static void CaptureFrame()
    {
        cam.Render();
        RenderTexture.active = screen;
        readback.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        RenderTexture.active = null;
        File.WriteAllBytes($"Recordings/frames/{frameCount++:00000}.jpg", readback.EncodeToJPG(92));

        int channels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
        using var samples = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * channels, Allocator.Temp);
        AudioRenderer.Render(samples);
        audioFile.Write(samples.Reinterpret<byte>(sizeof(float)).ToArray());
    }
}
