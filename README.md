# Event Track by Fofanius

An additional track for `Unity Timeline` that allows you to trigger public members of objects during playback.

## Usage

Add a new `Event Track`, create an `Event Clip` on it, select the **Target** object and **Method** you want to invoke.

### Limitations

- `Event Clip` allows to select only **public** methods with *no parameters* or *one parameter*.
- **Method Parameter** types are limited to the following: `int`, `float`, `double`, `bool`, `string`, `UnityEngine.Object`, `Vector2`, `Vector3`
- Currently, there is no support for `Undo/Redo` operations while editing **Target** or **Method** of an `Event Clip`.
- **Method** is invoked as soon as the playback head reaches *the beginning* of the clip.

### Usage Demo

![Watch Demo](Documentation~/demo.gif)

## Installation

Just add

```json
"com.fofanius.unity-tool.timeline.event-track":"https://github.com/Fofanius/unity-tool-timeline-event-track.git#VERSION"
``` 

line to your project `manifest.json` file.

Example with version 1.0.0:

```json
{
  "dependencies": {
    "com.fofanius.unity-tool.timeline.event-track":"https://github.com/Fofanius/unity-tool-timeline-event-track.git#1.0.0"
  }
}
```
