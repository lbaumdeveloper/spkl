# spkl web resources kit

Deploys and downloads Dynamics 365 web resources from this folder with spkl.

1. Set `solution` and `root` in `spkl.json`. `root` is the sub-folder with the web resource files; the path below it is the web resource name.
2. In VS Code: **Terminal → Run Task…** → `spkl: deploy webresources`, or in a terminal: `.\spkl.ps1 -Task webresources`.

Other tasks: `spkl: dry run webresources`, `spkl: download webresources`, `spkl: map local files to webresources`, `spkl: who am I`.

Without `SPKL_CONNECTION`, spkl shows a console login. Full guide: https://github.com/lbaumdeveloper/spkl/blob/main/docs/webresources-kit.md
