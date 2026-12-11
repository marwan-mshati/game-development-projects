# Unity: AR image tracking (AR Foundation)

An individual AR assignment (Unity 6, AR Foundation and ARCore, Android).

`Assets/NewMonoBehaviourScript.cs` contains the `ARImageTracker` component (the file name was left at Unity's default). It subscribes to `ARTrackedImageManager` changes and does three things:

- **Added images:** looks up the prefab and audio mapped to that reference image, instantiates it on the tracked image and starts a looping `AudioSource`.
- **Updated images:** follows the image's pose. It shows the object and plays the audio while `TrackingState.Tracking`, and hides and pauses it otherwise.
- **Removed images:** destroys the spawned object.

The 3D models, animations, background music and the built APK are not included. They are third-party or copyrighted, or too large.
