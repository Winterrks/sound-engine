# Night Signal

A Unity 6.3 package for quiet strategy games. Install the package with Unity Package Manager using the Git URL `https://github.com/Winterrks/sound-engine.git#v1.0.0` with repository access or install the bundled tarball locally.

Add the Winterrks.NightSignal component to one scene object with an active AudioListener in the scene. The component loops the ambience and exposes Report and Attack for occasional alerts. Set Ambience and Alerts between 0 and 1. No sound is generated at runtime.

## Production

The 30 second stereo loop uses whole cycles of each tone and periodically filtered noise. PCM import preserves the sample boundaries. The two event cues are separate from the loop.

See AGENTS.md for production credits.
