using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Diagnostics;
using System.IO;
using SLZ.Marrow.Warehouse;
using Debug = UnityEngine.Debug;

public class InstaTest : EditorWindow
{
    public LevelCrate levelCrate;
    public string barcode;
    public string executablePath = "";

    private bool _ready;
    
    private const string DefaultSteamPath = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\BONELAB\\BONELAB_Steam_Windows64.exe";
    private const string DefaultMetaLinkPath = "C:\\Program Files\\Oculus\\Software\\Software\\stress-level-zero-inc-bonelab\\BONELAB_Oculus_Windows64.exe";
    private const string ModDownloadURL = "https://thunderstore.io/c/bonelab/p/HL2H0/InstaTest/";

    [MenuItem("Tools/HL2H0/InstaTest")]
    static void Init()
    {
        var window = GetWindowWithRect<InstaTest>(new Rect(0,0,550,250));
        window.Show();
    }

    private void OnEnable()
    {
        executablePath = EditorPrefs.GetString("InstaTest_BONELAB_Executable", "");
    }

    void OnGUI()
    {
        _ready = levelCrate && !string.IsNullOrEmpty(executablePath);
        
        GUILayout.Space(5);
        var titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = 18
        };

        GUILayout.BeginVertical();
        EditorGUILayout.LabelField("InstaTest", titleStyle, GUILayout.ExpandWidth(true));
        EditorGUILayout.LabelField("v1.0.0",  new GUIStyle(GUI.skin.label){alignment = TextAnchor.MiddleCenter});
        GUILayout.EndVertical();
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Level Crate:", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        levelCrate = (LevelCrate)EditorGUILayout.ObjectField(levelCrate ,typeof(LevelCrate), false);
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space(5);
        
        EditorGUILayout.LabelField($"BONELAB Executable Path:", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(string.IsNullOrWhiteSpace(executablePath) ? "Not Specified..." : executablePath);

        EditorGUILayout.Space();
        
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Use MetaLink Default")) executablePath = DefaultMetaLinkPath;
        if (GUILayout.Button("Use Steam Default")) executablePath = DefaultSteamPath;
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Browse")) BrowseLocation();

        GUILayout.FlexibleSpace();
        
        EditorGUI.BeginDisabledGroup(!_ready);
        if (GUILayout.Button("Insta-Test!")) RunExecutable(executablePath);
        EditorGUI.EndDisabledGroup();

        GUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Made with ❤ by HL2H0", new GUIStyle(GUI.skin.label){alignment = TextAnchor.MiddleLeft});
        if (EditorGUILayout.LinkButton("Documentation"))
        {
            Application.OpenURL("https://docs.hl2h0.space/docs/InstaTest");
        }
        
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
    }

    private bool CheckForMod(string exePath)
    {
        var exeDir = Directory.GetParent(exePath);
        var modsFolder = $"{exeDir.FullName}\\Mods";
        var modExists = File.Exists($"{modsFolder}//InstaTest.dll");
        
        return modExists;
    }

    private void BrowseLocation()
    {
        executablePath = EditorUtility.OpenFilePanel("Select BONELAB Executable", "", "exe");
        if (string.IsNullOrWhiteSpace(executablePath))
        {
            EditorUtility.DisplayDialog("ERROR", "Invalid Path \nPlease select a valid path or select one of the default paths", "ok ):");
        }
    }

    private void RunExecutable(string exePath)
    {
        var modExists = CheckForMod(exePath);
        
        if (!modExists)
        {
            var response = EditorUtility.DisplayDialogComplex("WARNING",
                "InstaTest mod not found\nIn order for InstaTest to work, you'll need to have the mod and all of its dependencies installed",
                "Run Anyway", "Cancel", "Visit Mod Page");
            switch (response)
            {
                case 0:
                    break;
                case 1:
                    return;
                case 2:
                    Application.OpenURL(ModDownloadURL);
                    return;
            }
        }
        
        if (!File.Exists(exePath))
        {
            EditorUtility.DisplayDialog("ERROR", $"{exePath}\nDoesn't exist. Please select a valid executable path", "ok ):");
            return;
        }
        barcode = levelCrate.Barcode.ToString();
        
        EditorPrefs.SetString("InstaTest_BONELAB_Executable", exePath);
        
        Process.Start(executablePath, $"--insta-test {barcode}");
    }
}