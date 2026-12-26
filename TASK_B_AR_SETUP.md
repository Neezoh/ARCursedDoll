# Task B: AR floor placement

`Assets/Scenes/ARFloorTest.unity` is a separate test scene. It contains an AR
Session, XR Origin and camera, horizontal plane and raycast managers, a floor
indicator, and a reset button. It does not change the team's gameplay scenes.

## Test on Android

1. Use Unity 6000.3.31f1 with Android Build Support installed. Confirm that
   ARCore is enabled under **Project Settings > XR Plug-in Management > Android**.
2. Open `Assets/Scenes/ARFloorTest.unity`. In **File > Build Profiles**, select
   the included Android profile, which has its own scene list for this scene.
3. Confirm that the profile's Player Settings specify Android 10.0 (API 29) as
   the minimum API level. This is required for the current ARCore Required and
   Vulkan configuration; the project's global minimum API setting is unchanged.
4. Connect an ARCore-supported Android phone with USB debugging authorized.
   Build and run the profile. Allow camera access and install or update Google
   Play Services for AR if prompted.
5. Point the camera at a well-lit, textured floor and move slowly. When the
   indicator appears, tap a detected surface. Use **Reset placement** and tap
   again to check repositioning.

The indicator and placement accept tracked upward-facing horizontal planes;
AR Foundation can detect tables or other horizontal surfaces as well as floors.
The Unity editor alone does not verify physical camera or plane detection.

## Add the game assets later

The inactive environment template contains a temporary capsule marker and empty
slots named Doll, Room, and Ritual Item 1 through 3. When assets are available,
add each asset under its corresponding slot and disable the temporary marker.
The doll and room slots start at the placement origin. The three item slots have
provisional positions scattered within about one meter of the doll. Adjust all
positions, rotations, and scales for the actual models and room layout, using
Unity's meter scale. The template is placed as one group and oriented toward
the camera. Reset destroys the placed group, including any gameplay state stored
on its children.

The test scene is not yet connected to the team's UI or doll movement systems.
An Android test build succeeded, and a teammate reported that the test worked
on their phone. Placement with the actual assets still needs verification.
