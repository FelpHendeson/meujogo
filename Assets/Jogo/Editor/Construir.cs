using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Jogo
{
    /// <summary>
    /// Pela linha de comando: Unity.exe -batchmode -quit -projectPath . -executeMethod Jogo.Construir.Preparar
    /// e depois Jogo.Construir.Windows ou Jogo.Construir.Android. Também aparece no menu Jogo.
    /// </summary>
    public static class Construir
    {
        const string Cena = "Assets/Jogo/Luta.unity";

        [MenuItem("Jogo/Preparar projeto")]
        public static void Preparar()
        {
            if (!File.Exists(Cena))
            {
                var c = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(c, Cena);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Cena, true) };
            PlayerSettings.productName = "Meu Jogo";
            PlayerSettings.companyName = "Meu Jogo";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.meujogo.prototipo");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // 1 = só o Input System. Vale depois de reabrir o editor.
            var ajustes = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var entrada = ajustes.FindProperty("activeInputHandler");
            if (entrada != null) { entrada.intValue = 1; ajustes.ApplyModifiedPropertiesWithoutUndo(); }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Jogo/Gerar para Windows")]
        public static void Windows() => Gerar(BuildTarget.StandaloneWindows64, "Builds/Windows/MeuJogo.exe");

        [MenuItem("Jogo/Gerar para Android")]
        public static void Android() => Gerar(BuildTarget.Android, "Builds/Android/MeuJogo.apk");

        static void Gerar(BuildTarget alvo, string saida)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(saida));
            var r = BuildPipeline.BuildPlayer(new[] { Cena }, saida, alvo, BuildOptions.None);
            Debug.Log("[Construir] " + alvo + ": " + r.summary.result + ", " + r.summary.totalErrors + " erro(s), " + saida);
            if (r.summary.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
