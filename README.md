# LoadNormalizer
This is a mod for standardizing load times, for use in races.
## Settings
To modify load normalization settings, open the LoadNormalizer global settings file in the saves folder. On new installs, the file will be created after cleanly exiting the game with the mod installed. The LoadNormalizer version string includes a hash tied to the settings value. When SpeedupOnlyMode is enabled (see below), the hash is replaced by "SPEEDUP".

LoadNormalizer has the following settings.
- AutoUpdate: if active, the global settings will be replaced with new default values if LoadNormalizer updates to ship new defaults.
- AllowFetchBeforeCameraFade: if active, LoadNormalizer will allow loading to begin earlier than vanilla, during the camera fade out when leaving a scene. This saves up to 0.48 seconds (the approximate length of the fadeout) per load.
- Fetch, Activation, UnloadUnusedAssets, GarbageCollect, StartCall, LoadBoss, Interphase: the numbers for each setting are the normalization threshold for the corresponding phase of the load. For example, "Fetch": 0.6 means that if the measured time for the Fetch phase is 0.2 seconds, then a wait of 0.6 - 0.2 = 0.4 seconds will be imposed at the end of the load. If the measured time exceeds 0.6 seconds, then a warning will be logged, and there will be no normalization wait for the Fetch phase. Normalization waits for each phase are independent (i.e. if Fetch exceeds a 0.6 threshold by taking 0.65 seconds, then the wait at the end of the load is not reduced by 0.05 seconds). Skipped phases (e.g. LoadBoss on a non-boss scene) are not normalized.
- IgnoreLoadsInto, IgnoreLoadsFrom: specifies a list of scene names for which loads should not be normalized. By default, the only element is Room_Mender_House, so that there is no normalization when loading save states with DebugMod.
- SpeedupOnlyMode: when active, disables load normalization but keeps AllowFetchBeforeCameraFade to speed up loading in general.

## Finding the best settings
LoadNormalizer creates a file named "loadTimes.yaml" in the save folder, which accumulates data as you go through loads with LoadNormalizer enabled. This file can be opened with any text editor. Each block has the following fields:
- sceneName: the room which was loaded
- FetchBlocked: the amount of the time the game waited before starting to load. For normal scenes in the base game, this is roughly 0.48 seconds, and is tied to the camera fade. With AllowFetchBeforeCameraFade, this should be 0.
- Fetch: this is the main part of the load.
- ActivationBlocked: if FetchBlocked + Fetch are too short, then the game must wait to proceed with the load. In the base game this is uncommon. With AllowFetchBeforeCameraFade, this is where the load waits for the scene to finish fadeout.
- Activation, UnloadUnusedAssets, GarbageCollect, StartCall: these are other parts of the load with small contributions.
- LoadBoss: This phase occurs only for scenes which have a boss.
- Interphase: This aggregates time outside of the above phases, as defined by the game.

You should choose settings such that your times for each phase are consistently under the setting value. LoadNormalizer will log warnings in the ModLog when your times exceed their normalization thresholds by 0.05 seconds or more.