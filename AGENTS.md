# Night Signal

## Editing the package

- Keep the runtime compatible with Unity 6.3 and independent of game scripts.
- Keep audio clips in Runtime/Resources/NightSignal and preserve their Unity metadata when replacing them.
- Use PCM for the stereo loop. Check the transition from the last sample to the first after editing it.
- Keep ambience and alert volume controls independent.

## Testing a release

1. Install the packed archive in a clean Unity project with one active AudioListener.
2. In Play Mode listen through a full 30 second loop and trigger Report and Attack.
3. Mute each channel separately and check that the other channel still plays.
4. Check the Console for import errors and missing clips.
