Place TSLab 2.2 reference DLLs in this folder so the solution can compile against them.

Expected filenames:
- TSLab.Script.dll
- TSLab.Script.Handlers.dll
- TSLab.Script.Helpers.dll

The project uses MSBuild `HintPath` references pointing to `../lib`.
If these DLLs are not present, the references are skipped so the project can still build.
