# Project rules for Claude

## What this is

CSharpHandwriting is a Windows Forms application plus a class library that recognizes handwritten
digits with a convolutional neuronal network. It is a port of the CodeProject article
[Neural Network for Recognition of Handwritten Digits](https://www.codeproject.com/Articles/143059/Neural-Network-for-Recognition-of-Handwritten-Di),
which is itself a C# port of Mike O'Neill's MFC original. The repository is **not** published as a
NuGet package and has no installer: no `GeneratePackageOnBuild`, no push script, no `Setup` folder.

One solution `src/HandwrittenRecognition.sln` with exactly two projects:

- `src/NeuronalNetworkLibrary/NeuronalNetworkLibrary.csproj`, `OutputType` `Library`, the network
  itself.
- `src/HandwrittenRecognition/HandwrittenRecognition.csproj`, `OutputType` `WinExe`, the user
  interface. References the library.

Layout inside `src/NeuronalNetworkLibrary`:

- `NeuronalNetwork/NeuronalNetwork.cs`: the network. `Calculate` runs forward, `BackPropagate` and
  `BackPropagateSecondDerivatives` run backwards, `Serialize` reads and writes `*.nnt` files.
- `NeuronalNetwork/NeuronalNetworkForwardPropagation.cs`: base class of the two pattern classes in
  the application. Owns the mutexes, the Gaussian kernel and the distortion maps.
- `NeuronalNetworkLayers`, `NeuronalNetworkNeurons`, `NeuronalNetworkConnections`,
  `NeuronalNetworkWeights`: one `*List` class per element type, each deriving from `List<T>`. The
  layer holds the actual mathematics in `Calculate`, `BackPropagate` and
  `BackPropagateSecondDerivatives`.
- `ArchiveSerialization/Archive.cs`: `BinaryReader`/`BinaryWriter` wrapper with a `Read`/`Write`
  overload per primitive type. `Preferences.cs` reads `Settings.ini`.
- `DataFiles/NeuronalNetworkDatabase.cs`: reads the MNIST `idx3-ubyte` and `idx1-ubyte` files into
  `ImagePatterns`. `IniFile.cs` wraps `GetPrivateProfileString`.
- `ActivationFunctions/SigmoidFunction.cs`: `1.7159 * tanh(2/3 * x)`, so the output range is
  roughly -1.7 to +1.7 and **not** 0 to 1, despite the name and the comment in the file.
- `SystemGlobals.cs`: constants. `HighPerformanceTimer.cs`: `QueryPerformanceCounter`.
- `GlobalUsings.cs`: all usings of the project.

Layout inside `src/HandwrittenRecognition`:

- `MainForm.cs` plus `Mainform.Designer.cs`: the window. `CreateNeuronalNetwork` builds the fixed
  topology 841/1014/1250/100/10 with 0/156/7800/125100/1010 weights, the click handlers start the
  worker threads.
- `Patterns/NeuronalNetworkTestPatterns.cs` and `Patterns/NeuronalNetworkTrainPatterns.cs`: the
  thread bodies for recognizing and for training, both deriving from
  `NeuronalNetworkForwardPropagation`.
- `BackPropagationParametersForm.cs` plus `BackPropagationParameters.cs`: the dialog that asks for
  the learning rate and the thread count before a training run.
- `DelegateForm.cs`: base form that only declares the two delegate types the worker threads use to
  reach the UI.
- `Settings.ini`: the parameters, copied to the output directory with `CopyToOutputDirectory=Always`.
- `GlobalUsings.cs`: all usings of the project.

Repository root: `README.md` (the only user documentation), `Changelog.md`, `License.txt` (MIT),
`.gitattributes`, `.gitignore` and `Original/`. There is no `Updating.md` and no `HowToUse.md`.

`Original/` holds two zip files, `nnhandwrittencharreccssource.zip` with the C# sources of the
article and `handwritten_character_recognition.zip` with its binary release. Nothing in the build
touches them, they are the reference for "how did the original do it". The binary zip contains
`Data/nn23-12-2010.nnt`, a network trained by the original author, which this code still reads.
When behaviour looks wrong, diff against those sources first, most of the odd code in this
repository is faithful to them.

## Build

```powershell
dotnet build src/HandwrittenRecognition.sln
```

- Single target framework `net10.0-windows` in both projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64`, but nothing in the repository publishes.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in both projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- The only package reference is `GitVersion.MsBuild`, in both projects. Versions come out of the git
  tags, for example `1.0.8-1` for the first commit after tag `1.0.7`. Never edit a version property
  or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/HandwrittenRecognition.sln --source https://api.nuget.org/v3/index.json`.
- **There is no test project**, so `dotnet test` does nothing. A behaviour change is verified by
  running the application, or by a throwaway console project outside the repository that references
  both projects. Reflection reaches `MainForm.CreateNeuronalNetwork`, which is private and static,
  and `NeuronalNetworkDatabase.ImagePatterns` is a settable property, so a synthetic pattern set
  needs no MNIST file. Never claim a run happened without running it.
- Running the application itself needs the MNIST database, which is not in the repository, and it
  asks for the files through `OpenFileDialog`. Without them only the window comes up. See
  `README.md` for the order of the menu items.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- The variable names of the original are still visible in the loop bodies (`ii`, `jj`, `kk`, `n`).
  Inside those algorithms keep them, renaming them makes the comparison with the original sources
  in `Original/` impossible.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The library opens file dialogs.** `NeuronalNetworkDatabase.GetImageFileHeader` and
  `GetLabelFileHeader` show an `OpenFileDialog` and a `MessageBox` from inside the class library,
  which is why `NeuronalNetworkLibrary.csproj` has `UseWindowsForms` and a `-windows` target
  framework although it contains no form of its own. Any headless use of the library has to avoid
  `LoadDatabaseFiles` and fill `ImagePatterns` directly.
- **`MainForm.cs` but `Mainform.Designer.cs`.** The partial class is `MainForm`, the designer file
  and the resource file spell it `Mainform` with a lower case `f`. Both belong to the same class,
  renaming a file breaks the designer link.
- **The mutex list comes from the caller.** `MainForm` creates four mutexes and passes them to the
  pattern classes, which hand them to `NeuronalNetworkForwardPropagation.SetMutexes`. Index 0 guards
  the network and is taken inside `CalculateNeuronalNetwork`, index 1 the database, index 2 the back
  propagation bookkeeping, index 3 the pattern feeding. `SetMutexes` fills the list up to four
  entries, because a shorter list used to throw an `ArgumentOutOfRangeException` on the first
  calculation. Do not turn the property back into a private field of a subclass, that shadowing was
  exactly the bug fixed in 1.0.7.
- **The weight is a field behind the property.** `NeuronalNetworkWeight.Value` is backed by an
  explicit field so that `CompareExchangeValue` can hand a `ref` to
  `Interlocked.CompareExchange`. Several back propagation threads share the weights. An
  auto-property cannot do this, and exchanging into a local copy silently updates nothing, which is
  the other half of the 1.0.7 fix.
- **`Settings.ini` is read with the invariant culture.** The values use a dot as the decimal
  separator. `Convert.ToDouble` with a German culture reads `8.0` as `80` and `0.001` as `1`, so
  `Preferences.Get` parses with `CultureInfo.InvariantCulture` and falls back to the default value
  when a key is missing. The file is looked up next to the executable via `AppContext.BaseDirectory`
  and not in the working directory.
- **Everything about the MFC heritage in `ArchiveSerialization` is dead code.** `MfcArchive`,
  `MfcStringReader`, `IMfcArchiveSerialization`, `OleCurrencyStatus`, `OleDateTimeStatus` and
  `VersionException` are referenced by each other and by nothing else. They come from the original
  and are kept as documentation of the file format.
- **Four `Serialize` implementations are empty.** `NeuronalNetworkNeuron`, `NeuronalNetworkWeight`
  and `NeuronalNetworkConnection` implement `IArchiveSerialization` with an empty body,
  `NeuronalNetworkLayer.Serialize` writes and reads their content inline instead. The interface is
  implemented because the original did it that way.
- **Unused constants in `SystemGlobals`.** `SpeedOfLight`, `RandomMaximum`, `IntegerMaximum` and
  `VectorSize` are never read, and `VectorSize` exists a second time in `Preferences`. Only
  `ImageSize`, `Pi`, `UlongMaximum` and `GaussianFieldSize` are in use.
- **`SigmoidFunction` is documented as a plain sigmoid but is not one.** The class comment describes
  `1/(1+exp(-alpha*x))` with an output range of 0 to 1, the code computes
  `1.7159 * tanh(0.66666667 * x)`. The comment is inherited from the AForge class the file started
  as, the formula is the one LeCun uses. `DeSigmoid` is the derivative expressed through the output,
  which is why it takes the output and not the input.
- **The layer detects the bias connection by reference.** `NeuronalNetworkLayer.Calculate` compares
  `cit == nit.Connections[0]` to recognize the bias weight, instead of comparing the neuron index
  against `0xffffffff` as `BackPropagate` does. That is faithful to the original.
- **`ApplyDistortionMap` multiplies three of the four interpolation weights by `w1`.** The original
  has the same `w2 * w1 * ...`, `w3 * w1 * ...`, `w4 * w1 * ...`, which is almost certainly a typo
  in the article for `w2 * ...`. It only affects the distortions used during training, so it was
  left alone. If you fix it, say so in the changelog, the training result changes.
- **Two identical `Handwriting.ico`.** One in `src/` and one in `src/HandwrittenRecognition/`, byte
  for byte the same 182 KB. Only the one in the project directory is referenced as
  `ApplicationIcon`.
- **`AddObject` is a switch over magic numbers.** The worker threads call the delegate with an `int`
  from 1 to 9, and `MainForm.AddObject` maps those to the labels and list boxes. The numbers only
  exist in these two places, so a new message means adding a case and picking the next number.
  Cases 2 and 9 write the same label, cases 3 and 6 the same list box, that is not a mistake.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/HandwrittenRecognition.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`tanh`, `Simard`, `Levenberg`, `H_00E4mmer`, ...). Leave it alone.
- **`.gitattributes` sets `* text=auto`** and nothing else, every rule of the Visual Studio template
  below it is commented out. The two zip files under `Original/` are safe because git detects them
  as binary, any further binary file that is not detected needs its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.7.0 (2026-08-11)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.7`, `1.0.6`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.7.0`), the tag has three (`1.0.7`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.7-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
- The company name in the file headers is `Hämmer Electronics` with a real `ä`. Eight files in
  `ArchiveSerialization` had it replaced by a `U+FFFD` replacement character until 1.0.7. When an
  editor or a script mangles it, repair the encoding instead of writing `Haemmer`.
