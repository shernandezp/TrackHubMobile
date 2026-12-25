// Copyright (c) 2025 Sergio Hernandez. All rights reserved.
//
//  Licensed under the Apache License, Version 2.0 (the "License").
//  You may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
//
//      http://www.apache.org/licenses/LICENSE-2.0
//
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//  limitations under the License.
//

using TrackHubMobile.Interfaces.Services;
using TrackHubMobile.Utils;

namespace TrackHubMobile.ViewModels;

public partial class AboutViewModel(IAppInfo appInfo, IStorage storage) : BaseViewModel("About")
{
    public string? SignedInAs { get; private set; }

    public async Task LoadAsync() => SignedInAs = await storage.GetSecure(Constants.SignedInEmail);

    public string AppName => appInfo.Name;
    public string Version => appInfo.VersionString;
    public string Build => appInfo.BuildString;
}
