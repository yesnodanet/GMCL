# GLua-in-MDL Compiler for Garry's Mod

`gluamdl` is a small C#/.NET CLI wrapper around `studiomdl`. It lets a QC file contain GLua function blocks, embeds those functions into the compiled model through `$keyvalues`, and provides a Garry's Mod runtime loader that calls them from normal Lua.

## QC syntax

```qc
// glua:start hello(ply, value)
print("Hello from model", ply, value)
return true
// glua:end
```

Function names must match `[A-Za-z_][A-Za-z0-9_]*`. Parameters are normal Lua identifiers or a final `...`.

## Compile

### GUI

Run `GluaMdlCompiler.Gui.exe`, select:

- QC file
- optional `studiomdl.exe`
- Garry's Mod game folder
- optional addon folder for installing `lua/autorun/glua_model.lua`

Then press **Compile**. The log window shows the generated `$keyvalues` step and `studiomdl` output.

### CLI

```powershell
dotnet run --project src/GluaMdlCompiler -- compile examples/test_model.qc --studiomdl "C:\path\to\studiomdl.exe" --game "C:\path\to\garrysmod" --addon "C:\path\to\garrysmod\addons\my_addon"
```

`studiomdl` lookup order:

1. `--studiomdl`
2. `STUDIOMDL_PATH`
3. `PATH`

When GLua blocks are present, the CLI writes a temporary `*.gluamdl.*.qc` next to the source QC, injects a `gluamdl` `$keyvalues` block, runs `studiomdl -game <game> <generated.qc>`, then removes the temporary QC. Pass `--keep-temp` to keep it.

If `--addon` is passed, the runtime loader is installed to:

```text
<addon>/lua/autorun/glua_model.lua
```

## Call from GLua

```lua
local result = GLuaModel.Call("models/test_model.mdl", "hello", LocalPlayer(), 123)
```

The loader reads `util.GetModelInfo(modelPath).ModelKeyValues`, parses the embedded `gluamdl` block, decodes Base64 chunks, compiles the trusted GLua source with `CompileString`, caches it, and only executes functions when `GLuaModel.Call` is invoked.

## Build and test

```powershell
dotnet build
dotnet test
dotnet publish src/GluaMdlCompiler.Gui -c Release -r win-x64 --self-contained true
```

This project embeds GLua through standard QC `$keyvalues`; it does not patch `.mdl` binaries directly.
