LOW POLY MINIGOLF KIT  -  FREE EDITION
Version 1.0
====================================================================

Thank you for downloading!  /  Danke fuer den Download!

CONTENTS
--------
5 low poly models for minigolf, golf, party and casual physics games.
Full list with sizes and triangle counts: model_list.csv

  Models/GLB/     glTF binary (Godot, Unity with glTFast, Blender, web)
  Models/FBX/     FBX, texture embedded (Unity, Unreal)
  Models/OBJ/     OBJ + MTL + palette_minigolf.png (almost any program)
  Blender/        .blend file with all models, texture packed inside
  Textures/       palette_minigolf.png (256 x 256)

TECHNICAL DETAILS
-----------------
- Real-world scale in meters (Y-up in GLB/FBX as usual for engines).
- Course pieces are 1 x 1 m (long straight 1 x 2 m), pivot at the bottom center, the lane runs along Y.
  The playing surface is at 0.2 m (ramps rise 0.25 m). The cup is a dark disc: add your own trigger collider.
- All models share ONE palette texture and ONE material.
  Glow style borders and lamps use a second, emissive material with the same texture.
  Tip: keep texture filtering on "Point / Nearest" for crisp colors,
  or "Bilinear" if you prefer - both work because colors are flat areas.
- Flat shaded, closed meshes, no loose or floating parts (checked automatically).
- Tools stand upright with the handle end at the pivot. If you hold them
  in a character's hand, add an empty / socket at the grip.
- Import tested in Godot 4.7. FBX and OBJ are standard exports from Blender 5.2
  and were not tested in Unity or Unreal by us.

QUICK START
-----------
Godot:   drag the .glb files into your project.
Unity:   drag the .fbx files into Assets (or use .glb with glTFast).
Unreal:  Import the .fbx files; enable "Combine Meshes" if asked.
Blender: open Blender/*.blend or File > Import > glTF.

LICENSE
-------
See LICENSE.txt. Short version: use it in as many personal and commercial
games/projects as you like; do not resell or share the files themselves.

--------------------------------------------------------------------
KURZ AUF DEUTSCH
- 5 Low-Poly-Modelle in den Formaten GLB, FBX, OBJ und .blend.
- Massstab in Metern, Bahnteile 1 x 1 m, Spielflaeche auf 0,2 m Hoehe, eine gemeinsame Farbtextur.
- Das Loch ist eine dunkle Scheibe: eigenen Ausloeser (Trigger) dort setzen.
- Getestet in Godot 4.7. Unity/Unreal nicht von uns getestet (Standard-Formate).
- Lizenz: siehe LICENSE.txt. In beliebig vielen eigenen (auch kommerziellen)
  Projekten nutzbar, aber die Dateien selbst nicht weiterverkaufen oder weitergeben.
