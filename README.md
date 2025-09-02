# 🧠 CognitiveLoadMeasurer

This project is designed to measure, process, and analyze cognitive load based on the **Munzner Ranking** by integrating gaze data, brainwave data, task metrics, and visualization tools.

## 🧠 Munzner Ranking Overview

![Overview Diagram](docs/MunznerRanking.png)

> *The above figure is adapted from Tamara Munzner’s guidelines on the effectiveness of visual channels, as described in*  
> *“Visualization Analysis and Design” [7], with illustrations by Eamonn Maguire, AK Peters Visualization Series, CRC Press, 2014.*  
> *Licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).*





## 🧠 Emotiv Headset Compatibility

This project integrates with **Emotiv headsets** using the [Cortex API](https://emotiv.gitbook.io/cortex-api/), which provides access to real-time brainwave data (e.g., performance metrics, mental commands, raw EEG).

For system requirements and a list of **supported Emotiv devices and platforms**, see the official documentation:

👉 [Emotiv Cortex API – System Requirements & Supported Platforms](https://emotiv.gitbook.io/cortex-api#system-requirements-and-supported-platforms)

Ensure your headset and OS are compatible before running the application.


## 👁️ Eye Tracker Compatibility

This project uses the [Tobii Pro SDK](https://developer.tobiipro.com/tobiiprosdk/) via the `Tobii.Research` library to interface with eye tracking hardware.

For a list of **supported Tobii eye trackers**, refer to the official compatibility documentation:

👉 [Tobii Eye Tracker Compatibility List](https://developer.tobiipro.com/tobiiprosdk/eyetrackercompatibility.html)

Make sure your hardware is supported by the SDK to ensure accurate data collection and compatibility.

## 👁️ Eye Movement Calculation

While this project uses the `Tobii.Research` SDK to collect raw gaze data from supported Tobii eye trackers, it is important to note that the SDK **does not include built-in functionality to calculate eye movements** such as fixations or saccades.

To address this, the project integrates the open-source [UXI.GazeToolkit](https://github.com/martinkonopka/UXI.GazeToolkit) library, which provides configurable filtering and classification of gaze data into meaningful eye movements.

The UXI.GazeToolkit was adapted for compatibility with .NET 9 and integrated as a local SDK in folder "local-nuget-uxi.gazetoolkit" this repository.

## 🧾 License & Attribution

This project includes a modified version of [UXI.GazeToolkit](https://github.com/martinkonopka/UXI.GazeToolkit),  
originally developed by Martin Konopka and FIIT STU Bratislava.  
The original code is licensed under the BSD 3-Clause License.

This version was adapted for .NET 9 in 2025 by Marcel Claus, Human Data Interaction, Zuyd University of Applied Sciences, The Netherlands.




## 📦 Local SDK: UXI.GazeToolkit

This solution depends on a local NuGet SDK (`UXI.GazeToolkit`) for advanced gaze data filtering and processing.  
To ensure a smooth experience across development environments, the required `.nupkg` file is **included in the repository** in folder local-nuget-uxi.gazetoolkit


## 🔍 Project Structure (example)

- `Presentation/` – .NET MAUI UI layer
- `UseCases/` – Business logic
- `Domain/` – Core models and interfaces
- `Infrastructure/` – external dependencies such as Emotiv Cortex, Tobii.Research and db integration with Entity Framework repositories
- `local-nuget-uxi.gazetoolkit/` – NuGet packages used locally to generate an eye movements file based on Tobii.Research generated gaze data file.

---

## 📖 Getting Started

```bash
git clone https://github.com/your-org/CognitiveLoadMeasurer.git
cd CognitiveLoadMeasurer
dotnet restore
```

You're now ready to build and run the application.

## 📖 Emotiv Cortex integration
The Emotiv Cortex project in this solution is an adapted version of https://github.com/Emotiv/cortex-example. The core logic remained the same but extra error handling is implemented. There is one big difference;
- Sessions are created by the EmotivStreamManager
- Data sent by Emotiv is received and preprocessed by the EmotiveStreamManager
- Data is written to a csv by EmotivDataRecorder

   /// <summary>
   /// This class is responsible for all the logic around subscribing to Emotiv streams. The basic flow is as follows:
   ///
   /// 1. A session is established by calling StartSessionAsync() on the EmotivStreamManager.
   ///    This triggers `_ctxClient.CreateSession()` which eventually invokes `OnCreateSession`.
   ///    `OnCreateSession` raises the `OnSessionCreated` event in EmotivStreamManager,
   ///    which immediately subscribes to the required data streams via Cortex (`SubscribeToStreams(...)`).
   ///
   /// 2. As soon as the Cortex SDK confirms a subscription, it raises `OnStreamSubscribed`,
   ///    which passes the headers for each subscribed stream. At this point, the recording has **not yet started**.
   ///
   ///    👉 Because of this, headers must be **temporarily cached** in memory until the actual recording begins.
   ///    This is handled in `EmotivDataRecorder.HandleStreamSubscribed`, which stores headers in `_cachedHeaders`.
   ///
   /// 3. Recording officially begins when `EmotivDataRecorder.StartRecordingAsync(...)` is called.
   ///    This method:
   ///    - Creates the output file streams
   ///    - Registers `OnStreamSubscribed` and `OnDataReceived` event handlers
   ///
   ///    💡 **Important detail**: although `OnDataReceived += HandleDataReceived` is called *during* StartRecordingAsync,
   ///    **the Cortex SDK continues sending data indefinitely once subscribed.**
   ///
   ///    This means:
   ///    - Even if `OnDataReceived` wasn’t hooked up when the session was created, data will still arrive
   ///    - Once `HandleDataReceived` is attached, it will start receiving that stream of data (it wasn’t missed; it was just unobserved)
   ///
   /// 4. When data begins arriving in `HandleDataReceived`, the recorder:
   ///    - Writes the cached header for that stream (only once)
   ///    - Then writes each new data row with the selected timestamp format
   ///
   ///    ✅ Because the stream subscription happened *before* recording, and data is being sent continuously,
   ///    it’s safe to register `HandleDataReceived` just-in-time, at the point of recording.
   ///    The key is that **headers arrive early and must be cached**, but **data arrives continuously**, so we don’t miss it.

   /// IMPORTANT: The order of construction and event wiring is critical to ensure correct handling of Emotiv Cortex stream events.
   ///
   /// 🔁 WHY THIS MATTERS:
   /// The Cortex API (via WebSocket) immediately starts sending metadata (like stream headers) as soon as a session is created
   /// and streams are subscribed. These headers are sent only once (via the OnStreamSubscribed event),
   /// and must be captured immediately — otherwise they are lost.
   ///
   /// 💡 HOW THIS WORKS:
   /// 1. EmotivDataRecorder is registered as a singleton and constructed BEFORE any session is started.
   ///    This ensures it exists and is ready to subscribe to stream events when needed.
   ///
   /// 2. In this use case, we explicitly wire up the recorder to the stream manager **before** calling `StartSessionAsync(...)`.
   ///    This is done by calling:
   ///
   ///        emotivDataRecorder.WireUpToStreamEvents(emotivStreamManager);
   ///
   ///    This attaches the `HandleStreamSubscribed` and `HandleDataReceived` event handlers early,
   ///    so the recorder is ready to capture the one-time headers and begin processing data.
   ///
   /// 3. Only after wiring up the event handlers do we call:
   ///
   ///        await emotivStreamManager.StartSessionAsync(...);
   ///
   ///    This internally creates the session, subscribes to streams, and triggers `OnStreamSubscribed`,
   ///    which sends the headers. Because the recorder is already listening, it successfully caches the headers.
   ///
   /// 🛑 WARNING:
   /// If a future developer changes the order (e.g., starts the session before wiring up the handlers,
   /// or creates EmotivDataRecorder only during `StartRecordingAsync`), then `OnStreamSubscribed`
   /// will fire before the handler is attached — and the recorder will permanently miss the headers.
   /// This will result in incomplete or corrupted CSV output, with no column headers written.
   ///
   /// ✅ BEST PRACTICE:
   /// Always ensure `EmotivDataRecorder` is constructed and event handlers are wired up **before**
   /// any call to `StartSessionAsync` or anything that triggers stream subscription.
   ///
   /// This pattern ensures correct and consistent capture of headers and stream data across all recordings.

   /// </summary>
   /// <param name="connector"></param>
   /// <param name="cortexLogger"></param>


## 📖 Emotiv Cortex timestamps
Emotiv sends timestamps in Unix milliseconds since 1970-01-01T00:00:00Z
Our system aligns the first received sample to the moment the user starts recording
From that point on, all timestamps are derived from this aligned reference time.
Example: 
Emotiv generates: 
- e.Time = 1748337880123  // Milliseconds since 1970
- e.Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(e.Time) → 1970-01-21T05:38:57.880Z

Because Emotiv timestamps are based on 1970, they don’t reflect when the user actually started recording.
To fix this, we align the first Emotiv timestamp to the real recording start time.

Our app shifts the timestamp like this:

alignedTimestamp = e.Timestamp + (_recordingStartUtc - _firstEmotivTimestamp)

So now, alignedTimestamp is "faked" forward in time to represent present date, not in 1970.


Users can choose to store:
- Absolute times (UnixSeconds, UnixMilliseconds, ISO 8601)
- Relative times (ElapsedSeconds, ElapsedMilliseconds)


