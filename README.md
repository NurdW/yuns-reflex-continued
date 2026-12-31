# Yun's Reflex (Continued)

![](https://forge-static.sp-tarkov.com/mods/JDBSVJOrqh9BkLR5icRw01J0VoiXHnrIIjIXAeKJ.jpg)

**This is the continued edition** of Yun's Reflex Collection, maintained by
**GlassFullOfSlop**. It replaces the vanilla sight models with the community-made
versions originally created by **Yunthegane**, who allowed them to be released in an
updated mod. If you're looking for the original (no longer maintained), see
[The better reflex sight collection](https://sp-mod.com/mod/2289/the-better-reflex-sight-collection).

## Supported sights

- Axion Kobra EKP-8-02 / EKP-8-18
- Burris Fast Fire III
- EOTech HHS-1 hybrid sight (black and tan versions)
- Pilad P1x42
- EKB Okp-7 (picatini straps)
- Walther MRS
- Aimpoint Micro H-2
- Valday Krechet
- SIG Sauer ROMEO8T
- ELCAN Specter HCO
- BelOMO PK-06

Marks showcase: <https://imgur.com/a/XSH6dh2>

## Installation

1. Download `YunsReflex-Continued-<version>.zip` from the [releases page](../../releases).
2. Extract the zip **into your SPT folder** (the one containing `SPT_Runtime/`).
   It contains `SPT_Runtime/user/mods/YunsReflexCollection/` — merge when asked.
3. Start the server. The log should show `Yun's Reflex Collection Loaded!`.

Requires SPT `~4.1.0`.

## Building from source

```bash
dotnet build -c Release
```

The built mod lands in `bin/Release/YunsReflexCollection/`. To package a release zip,
copy the build output (DLL, `bundles.json`, `bundles/`) plus this README and LICENSE
into `SPT_Runtime/user/mods/YunsReflexCollection/` inside a zip (the `SPT_Runtime/`
prefix is required — it is where SPT 4.1 keeps `user/`, and The Forge file check enforces it).

## Credits

- **Yunthegane** — original sight bundles ("The better reflex sight collection")
- **Boogle** — "Old PK-06 Restoration", the basis for the PK-06
- **GlassFullOfSlop** — maintainer of this continued collection

Original authors explicit permission: [screenshot](docs/permission-yunthegane.png)

## License

MIT — see [LICENSE](LICENSE). Bundled asset permissions follow the original authors' allowances.
