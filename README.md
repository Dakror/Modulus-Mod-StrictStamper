Disables product swallowing behavior for Stampers.

Share
Report Abuse
Permissions and credits
This mod disables product swallowing behavior for Stampers. They will stop producing if either output is congested or not connected.

Uses Unity Mod Manager

In order to install the mod, add this to the file "UnityModManagerConfigLocal.xml" in the Unity Mod Manager installation directory with the following contents (adding the game to the manager):

﻿```xml
<GameInfo Name="Modulus">
    <Folder>Modulus</Folder>
    <ModsDirectory>Mods</ModsDirectory>
    <ModInfo>Info.json</ModInfo>
    <GameExe>Modulus.exe</GameExe>
    <EntryPoint>[UnityEngine.UIModule.dll]UnityEngine.Canvas.cctor:Before</EntryPoint>
    <StartingPoint>[Assembly-CSharp.dll]Presentation.UI.StartScreen.Start:After</StartingPoint>
</GameInfo>
```
