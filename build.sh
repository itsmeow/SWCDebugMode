#!/bin/bash

dotnet build --configuration Release
cp SWCDebugMode/bin/Release/netstandard2.1/SWCDebugMode.dll SWCDebugMode/Build/SWCDebugMode.dll
zip -j SWCDebugMode/Build/SWCDebugMode.zip SWCDebugMode/Build/SWCDebugMode.dll SWCDebugMode/Build/icon.png SWCDebugMode/Build/manifest.json SWCDebugMode/Build/README.md