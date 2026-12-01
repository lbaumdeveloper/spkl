# Web resources kit

For web resources that live in their own folder or repository, outside the Visual Studio solution. The kit is a zip with `spkl.exe`, a `spkl.json` that only has a `webresources` section and VS Code tasks. It needs no NuGet feed, no `Tooling` project and no build.

Each release has the zip `spkl-webresources-<version>.zip`:

| Platform | Where |
|---|---|
| GitHub | Release of the tag `v<version>` → **Assets** |
| GitLab | Release of the tag `v<version>` → **Assets → Packages**, stored in the generic package registry as `spkl-webresources` |

## Content

```
spkl-webresources-<version>.zip
├── .spkl/                 ← spkl.exe and the assemblies it needs
├── .vscode/tasks.json     ← VS Code tasks
├── spkl.json              ← webresources section only
├── spkl.ps1               ← runs .spkl\spkl.exe against spkl.json
├── SPKL-README.md
└── MIT-License.txt
```

The kit only runs `webresources`, `download-webresources`, `get-webresources` and `whoami`. `spkl.ps1` refuses every other task. It does not contain `CrmSvcUtil.exe`, `SolutionPackager.exe` or the attribute package, so plugins, workflow activities, early-bound types and solution packaging are not possible with it. Use the [`Tooling` project](getting-started.md) for those.

## Set up a folder

1. Download the zip.
2. Unblock it before extracting, otherwise Windows marks every extracted file as downloaded from the internet and `RemoteSigned` blocks `spkl.ps1`:

   ```powershell
   Unblock-File .\spkl-webresources-1.0.0.zip
   ```

   Or: right-click the zip → **Properties** → **Unblock**.
3. Extract it into the root of the folder you open in VS Code. If the folder already has `.vscode\tasks.json`, copy the tasks from the kit into it instead of overwriting it.
4. Edit `spkl.json`:

   ```json
   {
     "$schema": "https://raw.githubusercontent.com/lbaumdeveloper/spkl/main/docs/spkl.schema.json",
     "webresources": [
       {
         "profile": "default",
         "solution": "ContosoCore",
         "root": "WebResources\\",
         "autodetect": "yes"
       }
     ]
   }
   ```

   - `solution`: unique name of the solution the web resources are added to. Required; spkl never deploys to the default solution. `spkl.ps1` stops while it still says `<SolutionUniqueName>`.
   - `root`: folder with the web resource files, relative to `spkl.json`. With `autodetect`, the path below `root` is the web resource name: `WebResources\new_\js\account.js` → `new_/js/account.js`.
   - `root` must be a sub-folder. With `autodetect`, spkl deploys every file under `root`, so `spkl.ps1` stops if `root` contains `.spkl`. Keep `node_modules`, TypeScript sources and build tooling outside of `root` too, or deploy from a build output folder.

   All options are in the [spkl.json reference](spkl-json.md#webresources).
5. Commit the kit with the web resources, so every developer uses the same spkl version. If you would rather not commit binaries, add `.spkl/` to `.gitignore` and have everyone extract the same zip.

`spkl.ps1` needs a PowerShell execution policy that allows local scripts, e.g. `RemoteSigned`.

Resulting layout:

```
my-webresources/
├── .spkl/
├── .vscode/tasks.json
├── spkl.json
├── spkl.ps1
└── WebResources/
    └── new_/
        ├── js/account.js
        └── html/dialog.htm
```

## Connecting

Without a connection string, spkl shows the console login in the VS Code terminal. To skip it, set `SPKL_CONNECTION` (see [connecting](getting-started.md#4-connecting-to-dataverse) for the formats). For VS Code tasks set it as a user environment variable and restart VS Code:

```powershell
[Environment]::SetEnvironmentVariable('SPKL_CONNECTION', 'AuthType=AD;Url=https://crm.contoso.local/Contoso', 'User')
```

`-Connection` on `spkl.ps1` overrides it. Never commit connection strings.

## VS Code tasks

**Terminal → Run Task…** (or `Ctrl+Shift+P` → **Tasks: Run Task**):

| Task | Runs | What it does |
|---|---|---|
| `spkl: deploy webresources` | `spkl.ps1 -Task webresources` | Uploads changed files, adds them to `solution`, publishes them. |
| `spkl: dry run webresources` | `spkl.ps1 -Task webresources -DryRun` | Lists what would be created and updated; writes nothing. |
| `spkl: download webresources` | `spkl.ps1 -Task download-webresources` | Downloads the web resources of `solution` into `root`. Keeps existing local files. |
| `spkl: download webresources (overwrite local files)` | `… -Overwrite` | Same, but replaces local files. |
| `spkl: map local files to webresources` | `spkl.ps1 -Task get-webresources -Prefix <prefix>` | Asks for the publisher prefix, matches files under `root` to existing web resources and writes them into `files` in `spkl.json`. |
| `spkl: who am I` | `spkl.ps1 -Task whoami` | Shows the organization and user of the connection. |

The tasks are described in detail in [commands](commands.md#webresources).

## Terminal

```powershell
.\spkl.ps1 -Task webresources
.\spkl.ps1 -Task webresources -DryRun
.\spkl.ps1 -Task download-webresources -Overwrite
.\spkl.ps1 -Task get-webresources -Prefix new
.\spkl.ps1 -Task webresources -Profile test -Connection "AuthType=AD;Url=https://crm-test.contoso.local/Contoso"
```

## Bringing existing web resources under spkl

For a solution whose web resources already exist in the environment:

1. Set `solution` and `root` in `spkl.json`, keep `"autodetect": "yes"`.
2. Run `spkl: download webresources`. Every web resource of the solution is saved below `root` under its name.
3. Commit the files. From now on, `spkl: deploy webresources` deploys them.

`instrument` is for plugin code only and is not part of the kit. `get-webresources` (**map local files to webresources**) is for files whose local paths differ from their web resource names: it writes a `files` list with `uniquename` per file. Remove `autodetect` (or set it to `no`) to deploy from that list.

## Updating

Extract the zip of the new version over the folder, but keep your `spkl.json` and any changes to `.vscode\tasks.json`. Delete `.spkl\` first, so no assemblies of the old version are left behind.
