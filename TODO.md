# TODO

## v1.0.3 — SPT 4.1 port (this release)

- [x] Port to SPT 4.1 API (`IModMetadata`, `PostLoad`, `OnLoadAsync`, `bundles.json` pickup)
- [x] Version aligned in `YunsReflexCollection.cs` and `.csproj` (1.0.3)
- [x] Build verified (`dotnet build -c Release`, version string present in DLL)
- [x] Release zip packaged with correct SPT 4.1 layout (`SPT_Runtime/user/mods/YunsReflexCollection/`),
      named `YunsReflex-Continued-1.0.3.zip` (rebuilt 2026-12-31: first zip was rooted
      `user/mods/` which is the 4.0 layout — Forge file check rejected it)
- [x] "Yun's Reflex (Continued)" branding in mod name, log line, README, zip name, release title/notes
- [x] GitHub repo `NurdW/yuns-reflex-continued` created, tagged `1.0.3`, release published
      (old repo kept as git remote `upstream` = GlassFullOfSlop/YunsReflexCollection; tags use bare `1.0.3` like the old `1.0.0`/`1.0.2`)
- [ ] User: download the fixed zip from the release URL, upload to VirusTotal, copy scan link
- [ ] User: on Forge, edit version 1.0.3 (mod 2742) → replace the VirusTotal link → save;
      file checks re-run; once green, publish the version (fixes the "hidden" warning)
- [ ] Verify: Forge page shows 1.0.3, game log shows `Yun's Reflex Collection Loaded!`

## Later / ideas

- [ ] Check Fika compatibility and set it on the Forge version form if known
- [ ] Watch for SPT 4.1.x minor bumps; keep `SptVersion` range honest

## Notes / gotchas

- SPT 4.1 loads server mods from `SPT_Runtime/user/mods/`, **not** `BepInEx/plugins/` (3.x)
  and **not** a root-level `user/mods/` (4.0). The Forge zip must be rooted
  `SPT_Runtime/user/mods/YunsReflexCollection/` or the Forge file check fails
  ("Server Mod Location") and the mod silently won't load.
- Forge "VirusTotal Match" check: the VT link must be a scan of the **exact file the
  download link serves** (hash must match). Scan the zip *after* the final rebuild,
  ideally by downloading it from the GitHub release URL. Any zip rebuild invalidates the link.
- The Forge mod page is the existing one: <https://sp-mod.com/mod/2742/yuns-reflex-collection>
  (last published version there is 1.0.2 for SPT 4.0.13). This release adds 1.0.3.
- Forge has no file upload — the version form links to the GitHub release asset URL:
  https://github.com/NurdW/yuns-reflex-continued/releases/download/1.0.3/YunsReflex-Continued-1.0.3.zip
- `gh` commands in this folder default to the new repo (`gh repo set-default` was run).
- GUID is new (`com.slopbot.yunsreflexcontinued`) — the old
  `com.glassfullofslop.yunsreflexcollection` is taken by the 4.0-series release.
  Assembly/DLL name and install folder stay `YunsReflexCollection` (internal names only).
