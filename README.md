# TVindicators

A small collection of technical indicators implemented as a **TSLab** (.NET) library, with an API style inspired by TradingView/Pine Script (for example `ta.rma()` for Wilder’s RMA).

The goal of this repository is to:

- provide reusable, unit-testable indicator implementations (where applicable),
- expose them to **TSLab strategies** through a compiled DLL,
- keep the codebase easy to extend with additional indicators.

> Note: TSLab binaries are **not** redistributed here. You must reference the DLLs from your local TSLab installation.

---

## Repository layout

The repository is intended to follow a simple, repeatable structure:

```
.
├─ README.md
├─ src/
│  └─ TVindicators/
│     ├─ TVindicators.sln
│     ├─ TVindicators.csproj
│     ├─ Ta/
│     │  └─ Ta.cs              # TradingView-like facade: ta.rma, ta.ema, ...
│     └─ Indicators/
│        └─ Rma.cs             # Indicator implementation
└─ tests/
   └─ TVindicators.Tests/      # Optional (recommended) test project
```

If your local checkout does not yet contain the `src/` folder, use the layout above when you add the first indicator project.

---

## Dependencies (TSLab DLLs)

To build a plugin/library that can be loaded by TSLab, the project must reference assemblies shipped with your TSLab installation.

Typical required references include (names may vary by TSLab version):

- `TSLab.Script.dll`
- `TSLab.Script.Handlers.dll`
- `TSLab.DataSource.dll`
- `TSLab.Utils.dll`

### Where to find the DLLs

After installing TSLab, the assemblies are usually located under one of these folders:

- `C:\Program Files\TSLab\` (or similar)
- `C:\Program Files (x86)\TSLab\`
- the folder where your `TSLab.exe` resides

Add them to the project via **References → Add Reference… → Browse…**.

> Keep these references **local** (do not commit TSLab DLLs into this repository).

---

## Building with Visual Studio 2022

1. Install **Visual Studio 2022** with the **“.NET desktop development”** workload.
2. Install the targeting pack for the **.NET Framework version used by your TSLab installation** (commonly 4.7.2 or 4.8).
3. Open `src/TVindicators/TVindicators.sln`.
4. Ensure the class library project targets the correct framework (match TSLab).
5. Add references to the required TSLab DLLs (see above).
6. Build:
   - `Release` configuration is recommended for deployment.

The output will be a DLL (for example):

- `src/TVindicators/TVindicators/bin/Release/TVindicators.dll`

---

## Indicator documentation: `ta.rma()`

### What it is (theory)

`RMA` stands for **Running Moving Average** (also known as **Wilder’s smoothing**). It is the smoothing method used in classic indicators such as RSI and ATR.

Mathematically, RMA is equivalent to an EMA using:

- smoothing factor `alpha = 1 / length`

### Signature and parameters

`ta.rma(source, length)`

- `source`: the input series (price, returns, another indicator, …)
- `length`:
  - integer > 0
  - smoothing length / period

### Calculation steps

Given an input series `x[t]` and period `n`:

1. **Seed value** (first defined RMA):

   - `r[t0] = SMA(x, n)` computed over the first window of `n` valid values

2. **Recursive update** for subsequent bars:

   - `r[t] = (r[t-1] * (n - 1) + x[t]) / n`

This form is numerically stable and matches the commonly used TradingView/Pine interpretation.

### NA handling

TSLab and .NET typically represent missing values as `double.NaN`. For `ta.rma()` this repository follows these rules:

- If `source[t]` is `NaN`, then `rma[t]` is `NaN`.
- The output is `NaN` until the indicator can be seeded from an initial SMA:
  - the first defined value is produced after `length` valid (non-`NaN`) observations are available.
- If `NaN` values occur after the RMA has been seeded:
  - `rma[t]` is `NaN` for those bars,
  - the internal state is **not advanced** for missing bars,
  - when valid values resume, the calculation **continues from the last defined RMA value** (i.e., `NaN` does not reset the average).

---

## Deploying the compiled DLL into TSLab

1. Build the project in **Release**.
2. Copy the resulting DLL (and any companion DLLs your project depends on) into the folder where TSLab loads custom libraries/plugins.

Common locations (depending on TSLab version and configuration):

- `<TSLab install dir>\Plugins\`
- `<TSLab install dir>\Script\Lib\`

3. Restart TSLab.
4. In the strategy/block editor, locate the new blocks/handlers exposed by the library (often under a “Custom”/“Plugins” category).

Troubleshooting tips:

- If TSLab fails to load the plugin, verify:
  - the **target .NET Framework** matches TSLab,
  - the DLL is not blocked by Windows (File → Properties → “Unblock”),
  - all referenced assemblies are available.

---

## Adding new indicators

When you add a new indicator, follow the same pattern as `ta.rma()`:

1. Create a new implementation file under `src/TVindicators/Indicators/` (one indicator per file).
2. Add a public method to the `ta` facade (for example `Ta.cs`) so strategies call it consistently:

   - `ta.sma(...)`, `ta.ema(...)`, `ta.rma(...)`, etc.

3. Keep naming and behavior consistent:

- Validate parameters (`length > 0`, etc.).
- Decide and document NA handling.
- Prefer deterministic, series-in/series-out functions.

Optional but recommended:

- Add unit tests under `tests/` comparing the implementation against known-good values (for example, values exported from TradingView).

---

## License

If you intend to use this repository publicly, add a `LICENSE` file and clarify whether indicator implementations are provided under an open-source license.
