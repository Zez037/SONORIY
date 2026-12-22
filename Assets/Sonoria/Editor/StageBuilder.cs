using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Sonoria.Editor
{
    [InitializeOnLoad]
    public static class StageBuilder
    {
        internal static string Root => SessionState.GetBool("Sonoria.CampaignBuild", false) ? "Assets/Sonoria/Generated/Campaign" : "Assets/Sonoria/Generated/Stage01";
        static string ScenePath => Root + "/Stage01.unity";
        static string Apk => SessionState.GetBool("Sonoria.CampaignBuild", false) ? "Builds/Android/SONORIA-Campaign.apk" : "Builds/Android/SONORIA-Stage01.apk";
        const string Pending = "Sonoria.Stage01.AndroidPending";
        const BuildTarget Android = BuildTarget.Android;

        static StageBuilder()
        {
            if (SessionState.GetBool(Pending, false)) EditorApplication.delayCall += Resume;
        }

        [MenuItem("SONORIA/Build Stage 1", true)]
        static bool Ready() => !EditorApplication.isPlayingOrWillChangePlaymode &&
            !EditorApplication.isCompiling && !SessionState.GetBool(Pending, false);

        [MenuItem("SONORIA/Build Stage 1")]
        public static void Run()
        {
            SessionState.SetBool("Sonoria.CampaignBuild", false);
            Generate();
        }

        [MenuItem("SONORIA/Build Game", true)]
        static bool GameReady() => Ready();

        [MenuItem("SONORIA/Build Game")]
        public static void BuildGame()
        {
            SessionState.SetBool("Sonoria.CampaignBuild", true);
            Generate();
        }

        static void Generate()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                MakeFolder(Root);
                MakeFolder(Root + "/Art");
                MakeFolder(Root + "/UI");
                MakeFolder(Root + "/Audio");
                ConfigureGraphics();
                CreateScene();
                AddSceneToBuild();
                AssetDatabase.SaveAssets();

                if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, Android))
                {
                    Notify("Сцена готова. Для APK установите в Unity Hub модуль Android Build Support " +
                        "с Android SDK & NDK Tools и OpenJDK. Затем повторите SONORIA → Build Stage 1.");
                    return;
                }

                ConfigurePlayer();
                AssetDatabase.SaveAssets();
                if (Application.isBatchMode)
                {
                    if (EditorUserBuildSettings.activeBuildTarget != Android)
                        throw new InvalidOperationException("Для пакетной сборки укажите -buildTarget Android.");
                    BuildApk();
                    return;
                }

                // A target switch recompiles scripts. SessionState survives that reload.
                SessionState.SetBool(Pending, true);
                if (EditorUserBuildSettings.activeBuildTarget == Android)
                    EditorApplication.delayCall += Resume;
                else if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, Android))
                    throw new InvalidOperationException("Unity не смогла переключиться на Android.");
                else
                    EditorApplication.delayCall += Resume;
            }
            catch (Exception ex)
            {
                SessionState.EraseBool(Pending);
                if (Application.isBatchMode) throw;
                Report(ex);
            }
        }

        static void Resume()
        {
            if (!SessionState.GetBool(Pending, false)) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer)
            {
                EditorApplication.delayCall += Resume;
                return;
            }
            SessionState.EraseBool(Pending);
            try
            {
                if (EditorUserBuildSettings.activeBuildTarget != Android)
                    throw new InvalidOperationException("Переключение на Android не завершилось.");
                BuildApk();
            }
            catch (Exception ex) { Report(ex); }
        }

        static void MakeFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int i = path.LastIndexOf('/');
            MakeFolder(path.Substring(0, i));
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1))))
                throw new IOException(path);
        }

        static void ConfigureGraphics()
        {
            string dataPath = Root + "/MobileRenderer.asset";
            string pipelinePath = Root + "/MobileURP.asset";
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(dataPath);
            if (!data)
            {
                data = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(data, dataPath);
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (!pipeline)
            {
                pipeline = UniversalRenderPipelineAsset.Create(data);
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }
            pipeline.msaaSampleCount = 2;
            pipeline.renderScale = .9f;
            pipeline.shadowDistance = 34;
            pipeline.shadowCascadeCount = 1;
            pipeline.mainLightShadowmapResolution = 1024;
            pipeline.supportsCameraDepthTexture = false;
            pipeline.supportsCameraOpaqueTexture = false;
            pipeline.useSRPBatcher = true;
            EditorUtility.SetDirty(pipeline);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int old = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
                QualitySettings.vSyncCount = 0;
                QualitySettings.pixelLightCount = 1;
            }
            QualitySettings.SetQualityLevel(old, true);
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Sonoria";
            PlayerSettings.productName = "SONORIA";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "games.sonoria.echowastes");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(Android, false);
            PlayerSettings.SetGraphicsAPIs(Android, new[] { GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        }

        static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var art = new StageArt();
            var court = art.Court();
            var rig = new GameObject("Sonoria • Stage 1");
            StageInput input = TouchArt.Create(rig.transform);
            var player = StageArt.Node(rig.transform, "Traveller", new Vector3(0, .07f, -7));
            player.gameObject.layer = 2; // Excluded by Physics.DefaultRaycastLayers.
            var body = player.gameObject.AddComponent<CharacterController>();
            body.height = 1.86f;
            body.radius = .315f;
            body.center = new Vector3(0, .93f, 0);
            body.skinWidth = .035f;
            body.stepOffset = .31f;
            body.slopeLimit = 46;
            body.minMoveDistance = 0;
            var motor = player.gameObject.AddComponent<PlayerMotor>();
            motor.input = input;
            motor.pose = art.Scout(player);
            player.gameObject.AddComponent<AudioSource>().playOnAwake = false;
            motor.sound = player.gameObject.AddComponent<Footfalls>();
            motor.sound.step = Bake(Cue.Step);
            motor.sound.leap = Bake(Cue.Leap);
            motor.sound.land = Bake(Cue.Land);
            var view = StageArt.Node(rig.transform, "Orbit", new Vector3(0, 2.48f, -11.58f));
            view.localRotation = Quaternion.Euler(13, 0, 0);
            view.gameObject.tag = "MainCamera";
            var camera = view.gameObject.AddComponent<Camera>();
            camera.nearClipPlane = .055f;
            camera.farClipPlane = 240;
            camera.fieldOfView = 52;
            camera.allowHDR = false;
            camera.clearFlags = CameraClearFlags.Skybox;
            view.gameObject.AddComponent<AudioListener>();
            view.gameObject.AddComponent<UniversalAdditionalCameraData>();
            var orbit = view.gameObject.AddComponent<OrbitRig>();
            orbit.input = input;
            orbit.target = player;
            motor.orbit = orbit;

            if (SessionState.GetBool("Sonoria.CampaignBuild", false)) art.Campaign(court, rig, motor);
            GameObject environment = SavePrefab(court, "Courtyard");
            var campaign = rig.GetComponent<GameSession>();
            var beacons = campaign ? campaign.beacons : null;
            var enemies = campaign ? campaign.enemies : null;
            SavePrefab(rig, "TravellerRig");
            if (campaign)
            {
                campaign.beacons = beacons;
                campaign.enemies = enemies;
                PrefabUtility.RecordPrefabInstancePropertyModifications(campaign);
            }
            art.LightScene(environment.GetComponentInChildren<Light>());
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException("Не удалось сохранить " + ScenePath);
        }

        static AudioClip Bake(Cue cue)
        {
            string path = Root + "/Audio/" + cue + ".wav";
            File.WriteAllBytes(path, MovementSound.Render(cue));
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (!clip) throw new IOException(path);
            return clip;
        }

        static GameObject SavePrefab(GameObject source, string file)
        {
            var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(source, Root + "/" + file + ".prefab",
                InteractionMode.AutomatedAction, out bool ok);
            if (!ok || !prefab) throw new IOException("Ошибка создания " + file);
            return source;
        }

        static void AddSceneToBuild()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static void BuildApk()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath) scene = EditorSceneManager.OpenScene(ScenePath);
            var objects = scene.GetRootGameObjects();
            var motor = objects.SelectMany(o => o.GetComponentsInChildren<PlayerMotor>()).Single();
            if (!motor.orbit || motor.orbit.target != motor.transform || motor.input != motor.orbit.input ||
                !motor.pose || !motor.input || !motor.input.pad || !motor.input.knob || !motor.input.jump ||
                !motor.sound || !motor.sound.step || !motor.sound.leap || !motor.sound.land ||
                !RenderSettings.skybox || !RenderSettings.sun || !(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset))
                throw new InvalidOperationException("Проверка сцены перед сборкой не пройдена.");
            string outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Apk));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath }, target = Android, locationPathName = outputPath, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded || !File.Exists(outputPath))
                throw new InvalidOperationException("Ошибка сборки APK. Подробности в Console.");
            Debug.Log("SONORIA • " + outputPath);
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(outputPath);
        }

        static void Report(Exception ex)
        {
            Debug.LogException(ex);
            Notify(ex.Message);
        }

        static void Notify(string message)
        {
            if (Application.isBatchMode) throw new InvalidOperationException(message);
            EditorUtility.DisplayDialog("SONORIA • Этап 1", message, "OK");
        }
    }
}
