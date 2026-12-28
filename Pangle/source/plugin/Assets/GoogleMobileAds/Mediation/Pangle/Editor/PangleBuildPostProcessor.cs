// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

#if UNITY_IPHONE || UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace GoogleMobileAds.Mediation.Pangle.Editor
{
    /// <summary>
    /// Post-process build script that copies Pangle's PAGAdSDK.bundle from the
    /// Swift Package Manager build output into the main app bundle.
    /// </summary>
    public static class PangleBuildPostProcessor
    {
        private const string CopyBundlePhaseName = "Copy PAGAdSDK.bundle";
        private const string ShellPath = "/bin/sh";
        private const string AddBundleErrorMessage =
            "[GoogleMobileAds] Failed to add PAGAdSDK.bundle to the main app bundle. " +
            "Please make sure that Copy Bundle Resources contains PAGAdSDK.bundle.";

        private const string CopyBundleScript =
            "set -e\n" +
            "dest_dir=\"${TARGET_BUILD_DIR}/${UNLOCALIZED_RESOURCES_FOLDER_PATH}\"\n" +
            "mkdir -p \"$dest_dir\"\n" +
            "for bundle in \\\n" +
            "  \"${BUILT_PRODUCTS_DIR}/AdsGlobalPackage_AdsGlobalPackage.bundle/PAGAdSDK.bundle\" \\\n" +
            "  \"${BUILT_PRODUCTS_DIR}/PAGAdSDK.bundle\"; do\n" +
            "  if [ -d \"$bundle\" ]; then\n" +
            "    dest=\"$dest_dir/PAGAdSDK.bundle\"\n" +
            "    rm -rf \"$dest\"\n" +
            "    cp -RfL \"$bundle\" \"$dest\"\n" +
            "    exit 0\n" +
            "  fi\n" +
            "done\n" +
            "if [ -d \"$dest_dir/PAGAdSDK.bundle\" ]; then\n" +
            "  exit 0\n" +
            "fi\n" +
            "echo \"error: [GoogleMobileAds] PAGAdSDK.bundle not found. " +
            "Pangle ads won't load. In Xcode, select File > Packages > Reset Package Caches " +
            "and rebuild. Alternatively, try a clean build in Unity.\"\n" +
            "exit 1\n";

        [PostProcessBuild(999)]
        public static void OnPostProcessBuild(BuildTarget buildTarget, string pathToBuiltProject)
        {
            if (buildTarget != BuildTarget.iOS)
            {
                return;
            }

            string projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            if (!File.Exists(projectPath))
            {
                Debug.LogError(AddBundleErrorMessage);
                return;
            }

            PBXProject project = new PBXProject();
            project.ReadFromFile(projectPath);

            string mainTargetGuid = project.GetUnityMainTargetGuid();
            if (string.IsNullOrEmpty(mainTargetGuid))
            {
                Debug.LogError(AddBundleErrorMessage);
                return;
            }

            if (string.IsNullOrEmpty(
                    project.GetShellScriptBuildPhaseForTarget(
                        mainTargetGuid,
                        CopyBundlePhaseName,
                        ShellPath,
                        CopyBundleScript)))
            {
                project.AddShellScriptBuildPhase(
                    mainTargetGuid,
                    CopyBundlePhaseName,
                    ShellPath,
                    CopyBundleScript);
                project.WriteToFile(projectPath);
            }
        }
    }
}
#endif
