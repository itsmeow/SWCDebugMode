#!/bin/bash

dotnet build --configuration Release
mkdir -p SWCDebugMode/Build/BepInEx/plugins
cp SWCDebugMode/bin/Release/netstandard2.1/SWCDebugMode.dll SWCDebugMode/Build/BepInEx/plugins/SWCDebugMode.dll
cd SWCDebugMode/Build
zip SWCDebugMode.zip icon.png manifest.json README.md BepInEx/plugins/SWCDebugMode.dll
cd ../../
