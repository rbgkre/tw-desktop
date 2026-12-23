# TW Desktop

**Windows only (x64) | Arabic + English | Experimental preview**

## Quick start / بداية سريعة

1. [Download the complete source ZIP](https://github.com/rbgkre/tw-desktop/releases/download/v0.8.1-preview/TW-08-Public-Source.zip) and extract it.
2. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and the official Freefall client separately.
3. Follow the build instructions below, then try a simple local command as a standard Windows user.

**لويندوز فقط:** حمّل المصدر الكامل وفك الضغط، وثبّت المتطلبات ثم اتبع خطوات البناء أدناه. المشروع تجريبي وغير مكتمل.


An independent, experimental bilingual Windows desktop interface for voice and text requests, built in C# / WPF and integrating the upstream [Freefall](https://github.com/walidboulanouar/freefall) Windows client. Not an official Freefall or OpenAI product.

## Status

TW-08 ImageFix is an **experimental preview**, not a production-ready or digitally signed application. A hosted Windows test verified the main window, four Arabic tabs, local preview, rejection/cancellation, and clean shutdown. The settings selection/save test did not complete; microphone and live model execution are not verified. No API keys or user records are shipped.

## Build from source

- Windows x64, [.NET 8 Desktop Runtime / SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- For desktop tasks, install the official [Freefall v0.3.0 client](https://github.com/walidboulanouar/freefall/releases/tag/v0.3.0) separately. Freefall is not bundled here.
- Open `FreefallReview.csproj` with a compatible .NET development environment, or publish on Windows: `dotnet publish FreefallReview.csproj -c Release -r win-x64 --self-contained false`.
- Run as a standard user, not Administrator. Never disable endpoint security to run this software.
- Configure your own provider key only in the application settings. Do not share credentials. Screen/audio requests may send data to the configured provider; check its policies and costs.
- Start with local, non-sensitive commands and previews. Some operations need explicit confirmation. Use the Stop button to cancel; it does not undo previous actions.

## Contributing

Fork the repository, make changes in your own branch, and share improvements via pull requests. Preserve approval gates and avoid collecting personal data or secrets. If reporting a problem, include reproduction steps and sanitized logs, not keys, screenshots of private content, or credentials.

## License and attribution

The TW source is released under the MIT License. See `LICENSE`. Freefall is a separate MIT-licensed project by its upstream contributors; see [the upstream repository](https://github.com/walidboulanouar/freefall) for its license and credits. No upstream binary or provider credential is included.

---

واجهة تجريبية عربية وإنجليزية لويندوز. الكود مفتوح للتطوير والمساهمة، لكن الوظائف غير المختبرة موضحة أعلاه. لا تشغّلها بصلاحيات المسؤول ولا تشارك مفاتيح API أو سجلات شخصية.


## A note from the creators

This is an unfinished project, and there is still a lot to improve. We did our best with the limited experience we had, and this is as far as we have been able to take it. We are sharing our work openly in the hope that others will continue it, improve it, and create new versions in the future.

هذا المشروع غير مكتمل، ولا يزال ينقصه الكثير. بذلنا جهدنا وسوينا اللي علينا بحدود خبرتنا، وهذه هي النتيجة التي وصلنا إليها. نشرناه مفتوح المصدر على أمل أن يكمل الآخرون تطويره ويخرجون منه نسخًا أفضل مستقبلًا.

**Download the full source:** [TW-08-Public-Source.zip](https://github.com/rbgkre/tw-desktop/releases/tag/v0.8.1-preview) (includes the complete project and media assets).
