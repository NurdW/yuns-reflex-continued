# TODO

## v1.0.3 — SPT 4.1 port (this release)

- [x] Port to SPT 4.1 API (`IModMetadata`, `PostLoad`, `OnLoadAsync`, `bundles.json` pickup)
- [x] Version aligned in `YunsReflexCollection.cs` and `.csproj` (1.0.3)
- [x] Build verified (`dotnet build -c Release`, version string present in DLL)
- [x] Release zip packaged with correct SPT 4.x layout (`user/mods/YunsReflexCollection/`),
      named `YunsReflex-Continued-1.0.3.zip`
- [x] "Yun's Reflex (Continued)" branding in mod name, log line, README, zip name, release title/notes
- [x] GitHub repo `NurdW/yuns-reflex-continued` created, tagged `1.0.3`, release published
      (old repo kept as git remote `upstream` = GlassFullOfSlop/YunsReflexCollection; tags use bare `1.0.3` like the old `1.0.0`/`1.0.2`)
- [ ] User: upload zip to VirusTotal, copy scan link
- [ ] User: add version 1.0.3 on The Forge (mod 2742) using the copy-paste block
- [ ] Verify: Forge page shows 1.0.3, game log shows `Yun's Reflex Collection Loaded!`

## Later / ideas

- [ ] Check Fika compatibility and set it on the Forge version form if known
- [ ] Watch for SPT 4.1.x minor bumps; keep `SptVersion` range honest

## Notes / gotchas

- SPT 4.x loads server mods from `user/mods/`, **not** `BepInEx/plugins/` (that was 3.x).
  The Forge zip must be rooted `user/mods/YunsReflexCollection/` or the mod silently won't load.
- The Forge mod page is the existing one: <https://sp-mod.com/mod/2742/yuns-reflex-collection>
  (last published version there is 1.0.2 for SPT 4.0.13). This release adds 1.0.3.
- Forge has no file upload — the version form links to the GitHub release asset URL:
  https://github.com/NurdW/yuns-reflex-continued/releases/download/1.0.3/YunsReflex-Continued-1.0.3.zip
- `gh` commands in this folder default to the new repo (`gh repo set-default` was run).
- GUID is new (`com.glassfullofslop.yunsreflexcontinued`) — the old
  `com.glassfullofslop.yunsreflexcollection` is taken by the 4.0-series release.
  Assembly/DLL name and install folder stay `YunsReflexCollection` (internal names only).
