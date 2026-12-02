// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//      http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using GoogleMobileAds.Mediation.AdSurge.Common;

namespace GoogleMobileAds.Mediation.AdSurge
{
    public class AdSurgeClientFactory
    {
        public static IAdSurgeClient CreateAdSurgeClient()
        {
            #if UNITY_EDITOR
            return new GoogleMobileAds.Mediation.AdSurge.Common.PlaceholderClient();
            #elif UNITY_ANDROID
            return GoogleMobileAds.Mediation.AdSurge.Android.AdSurgeClient.Instance;
            #elif UNITY_IOS
            return GoogleMobileAds.Mediation.AdSurge.iOS.AdSurgeClient.Instance;
            #else
            return new GoogleMobileAds.Mediation.AdSurge.Common.PlaceholderClient();
            #endif
        }
    }
}
