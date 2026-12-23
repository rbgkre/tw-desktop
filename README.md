<p align="center"><img src="TW.png" alt="TW original logo" width="140"></p>

# TW Desktop

**v0.8.1-preview (TW-08 ImageFix) · Windows x64 only · C# / WPF · Arabic + English · MIT**

> [!WARNING]
> **DEVELOPERS ONLY — NOT USABLE AS A CONSUMER PRODUCT.** This is unfinished experimental source code for inspection, development and improvement. It is not suitable for real-world or everyday use, and no future release or maintenance schedule is promised.
>
> **للمطورين فقط: النسخة الثامنة غير صالحة للاستخدام الفعلي أو اليومي.** المشروع غير مكتمل، ولا يوجد وعد بإصدارات جديدة.

An independent experiment in a bilingual Windows desktop assistant for voice and text, integrating the separately installed [Freefall](https://github.com/walidboulanouar/freefall) client. It is not an official Freefall or OpenAI product.

**[Current source — v0.8.1-preview](https://github.com/rbgkre/tw-desktop/releases/tag/v0.8.1-preview)** · **[Historical archive — versions 01–07](https://github.com/rbgkre/tw-desktop/releases/tag/v0.7.0-history)** · **[License](LICENSE)**

## Original vision (not delivered yet)

The ambition was to build a lightweight, fast and dependable Windows assistant that understands natural Arabic and English, accepts voice and text, opens applications, writes and interacts with the desktop, and helps with programming. Users would be free to choose their AI provider and model, while retaining control over what the assistant does. The long-term direction was practical accessibility and helpful automation, not just opening applications.

This is the original intent, not a feature promise, roadmap or commitment to a future release. The current implementation falls short of this vision.

## What TW explores

- Arabic and English desktop interface, voice and text requests.
- Configurable provider and model, local command previews, settings and activity log.
- A programming workspace and an interface for desktop tasks through Freefall.
- Explicit confirmation gates and cancellation for supported operations.

These are experimental components, not guarantees of working functionality.

<details>
<summary>Original visual identity</summary>

![TW original nebula visual asset](Nebula.png)

This is the project's original visual theme, not a screenshot of completed functionality.
</details>

## AI model experiments — unsuccessful

The project explored Google Gemini and OpenRouter for command interpretation. The effort did not achieve reliable command understanding or dependable desktop operation. In the creator’s own trials, the free OpenRouter options in particular failed to provide a workable experience with TW. The available model choices in this snapshot are:

| Provider | Model identifier in source |
| --- | --- |
| Google Gemini | `gemini-3.5-flash-lite` |
| OpenRouter | `openrouter/free` |
| OpenRouter | `google/gemma-3-27b-it:free` |
| OpenRouter | `qwen/qwen2.5-vl-72b-instruct:free` |

These identifiers reflect the original configuration, not a guarantee that every option was successfully tested, remains available, or works with TW. The overall attempt was unsuccessful; this is not a claim that the providers or models themselves are inherently defective.



## Current status and known limitations

| Area | Status |
| --- | --- |
| Launch and basic navigation | Main window, four Arabic tabs, local preview, rejection, cancellation and clean shutdown verified in a hosted Windows test. |
| Microphone | Worked in the creator's local trial; full voice behavior has not been independently verified. |
| Command understanding | **Unreliable across command types.** The selected model often fails to understand ordinary requests, including typing. A basic calculator launch worked in the creator's trial; this is not evidence that other commands work reliably. |
| Settings and model changes | The selection/save test did not complete. Persistence and live provider/model execution are not fully verified. |
| Readiness | Unsigned, unfinished developer preview; not a stable or consumer-ready application. |

Security checks do not guarantee safety. No API keys or user records are shipped. Do not disable security protections or run as Administrator.

## Test environments and security checks

- **Hosted Windows (GitHub Actions):** Windows x64 with .NET 8; the corrected preview passed nine basic UI and execution checks, including launch, tab navigation, local preview, rejection, cancellation and clean shutdown. Settings/model selection and complete live automation were not verified.
- **Local Windows:** Microsoft Defender scanned the earlier security-review ZIP and its extracted files with no threats reported. The creator later opened the corrected preview after installing .NET 8 Desktop Runtime and confirmed microphone input and basic calculator launch; model command understanding remained unreliable.
- **Linux cloud environment:** used for source preparation and packaging, not native Windows application execution.
- **Security review:** Microsoft Defender reported no threats for the corrected preview during the hosted Windows test. These limited scans and tests do not establish that the software is secure, fully functional or fit for production. The preview remains unsigned and for developers only.

## Developer quick start (Windows only)

1. [Download the full source archive](https://github.com/rbgkre/tw-desktop/releases/download/v0.8.1-preview/TW-08-Public-Source.zip), which contains the complete source tree and media assets. Extract it into a separate development folder. The repository's automatic source ZIP does not contain the entire project.
2. Install the official [.NET 8 Desktop Runtime / SDK](https://dotnet.microsoft.com/download/dotnet/8.0) for Windows x64. For desktop tasks, install the official [Freefall v0.3.0 client](https://github.com/walidboulanouar/freefall/releases/tag/v0.3.0) separately; it is not bundled.
3. Inspect the source in your development environment. Developers can build on Windows using the project file `FreefallReview.csproj` and the command below. Test only in a controlled development environment as a standard user.

```powershell
dotnet publish FreefallReview.csproj -c Release -r win-x64 --self-contained false
```

If investigating integrations, use your own authorized provider credentials only in settings, never share them. Screen/audio requests may send data to the configured provider; review its policies and costs. Start with local, non-sensitive previews. The Stop button cancels supported work, but does not undo previous actions.

## Development history

The [historical source archive](https://github.com/rbgkre/tw-desktop/releases/tag/v0.7.0-history) contains separate folders and READMEs for the seven earlier checkpoints, with shared visual assets stored once. They predate later corrections and are for reference only.

| Version | Main change |
| --- | --- |
| 01 | Initial development checkpoint. |
| 02 | Preferences, Arabic main window and application catalog. |
| 03 | Client integration, settings and keyboard shortcuts. |
| 04 | Initial programming core. |
| 05 | Programming view and Windows policy integration. |
| 06 | Review checkpoint; application code unchanged from 05. |
| 07 | Navigation, settings and programming UI refinements. |
| 08 | Current developer preview, including startup image corrections. |

## Contributions and community

Anyone interested in the project is welcome to download the full source, create a separate fork, and improve it under the MIT License. [Report issues](https://github.com/rbgkre/tw-desktop/issues) or [submit a pull request](https://github.com/rbgkre/tw-desktop/pulls) if you wish. Include expected and actual behavior, reproduction steps, Windows version and sanitized errors. Preserve approval gates and never share credentials or private screenshots. There is no commitment to future releases or response times.

## License and attribution

TW source is released under the [MIT License](LICENSE). Freefall is a separate MIT-licensed project by its upstream contributors; see [its repository](https://github.com/walidboulanouar/freefall) for its own license and credits. No upstream binary or provider credential is included.

## A note from the creators

After roughly eight iterations, this is the final result we were able to reach with our current experience. It remains unfinished and has a lot of room for improvement. We did our best and are sharing it openly in the hope that others will continue it and create better versions in the future.

بعد نحو ثماني نسخ من التطوير، هذه هي النتيجة التي استطعنا الوصول إليها بحدود خبرتنا الحالية. المشروع غير مكتمل ولا يزال ينقصه الكثير. بذلنا جهدنا وسوينا اللي علينا، ونشرناه مفتوح المصدر على أمل أن يكمل الآخرون تطويره مستقبلًا.

## Thanks and appreciation / شكر وتقدير

Our sincere thanks and appreciation to everyone who contributes to this project in the future, improves it, fixes its shortcomings, or builds something better from it. We appreciate every contribution, big or small.

خالص الشكر والتقدير لكل من سيعمل على تطوير هذا المشروع مستقبلًا، ويساهم في تحسينه وإصلاح نواقصه أو بناء نسخ أفضل منه. نقدّر كل مساهمة مهما كانت بسيطة.
