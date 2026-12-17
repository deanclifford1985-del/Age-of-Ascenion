# Workshop export

The [Rank I comparison](../../Review/Production/Crown/README.md) records the initial Unity inspection. The body inputs live under ArtSource, separate from the Unity asset database. Git LFS is required. Keep the three material maps embedded in each original glTF binary.

To reproduce the first five rigs, run the following command in PowerShell at the Unity project root with Blender 5.3 installed. The script operates in a new Blender process and writes derived data only. It does not need generation credentials.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' --background --factory-startup --threads 6 --python-exit-code 1 --python Tools/ArtProduction/rig.py -- Settler-I Lumberjack-I Gatherer-I Builder-I Ranger-I
```

- A local file with the same name in `Builds/Production/Incoming` takes precedence during look development. Clear that override in a clean checkout for a reproducible export.
- `Builds/Production/Blender` receives an editable, packed .blend with a real armature and rest landmarks. The original GLB is untouched.
- The Unity output is `Assets/LivingSettlement/Resources/Workshop`. Each .aoa contains a single hierarchy, absolute bind landmarks, and three skinned meshes. The importer checks the bone indices, weight sums and geometry, reassembles inverse bind transforms, recalculates tangents, and uploads the static vertex buffers. Preserve the .meta files.
- The source UVs are retained. Body maps use 2048 color, 1024 tangent-space relief and 512 occlusion, roughness and metallic. The latter two maps are linear. No reference image is rendered as a character.
- `inspect_source.py` reports geometry, bounds and material slots for GLBs. `probe.py` renders an unrigged lineup of incoming bodies to inspect proportions before skinning. `studio.py` produces four-angle Blender views.
- In Unity choose **Ascension → Art → Open production review** and press Play. Q and E turn the subjects, the arrow keys change action, H toggles labels, L changes mesh resolution and Space pauses playback. The artist view has no effect on game progress.

Keep any future retargeted poses observational. Only the settlement owns movement, cargo, productive credit and professional training.

## Export all 37 sources

The repository contains 26 skinned character inputs, two static building inputs and Blender construction scripts for nine mechanical rigs. The last group covers the B01 wagon, four Catapults and four Trebuchets. The additional equipment and variations live in [Workshop](../../Assets/LivingSettlement/Workshop) and use the 37 exported assets. Rank IV of the Ancient Treewalker has its own sculpt.

Use a fresh checkout and a separate export folder for experiments. These commands rewrite the derived files under `Assets/LivingSettlement/Resources/Workshop` and the editable copies in `Builds/Production/Blender`. Back up any hand edits first. Keep the Unity Editor closed during a full export.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
$base = @('--background', '--factory-startup', '--threads', '6', '--python-exit-code', '1')
$characters = Get-ChildItem ArtSource/Crown,ArtSource/Grove -File -Filter '*.glb' |
    Where-Object { $_.BaseName -notin 'Crown-Camp','Crown-Shed' } |
    Select-Object -ExpandProperty BaseName
& $blender @base --python Tools/ArtProduction/rig.py -- @characters
if ($LASTEXITCODE) { throw 'Character export failed' }
& $blender @base --python Tools/ArtProduction/architecture.py
if ($LASTEXITCODE) { throw 'Architecture export failed' }
& $blender @base --python Tools/ArtProduction/wheelwright.py -- B01 Catapult Trebuchet bake
if ($LASTEXITCODE) { throw 'Mechanical export failed' }
& $blender @base --python Tools/ArtProduction/verify_blends.py
if ($LASTEXITCODE) { throw 'Source audit failed' }
```

The [audit](verify_blends.py) reopens each editable file with embedded script execution disabled. It checks UVs, weights, packed textures, armatures, glTF source hashes and the exported joint names and level counts. It writes `Builds/Production/BlenderAudit.csv` without saving any changes to the models. For a portable archive use `python -B Tools/SettlementChecks/package_sources.py blender Builds/Editable.zip` and choose an unused path.

## Check a change

1. Reopen Unity, wait for compilation and inspect the Console. Compare the body and equipment first in the [isolated review scene](../../Assets/Scenes/Production%20Review.unity).
2. Use **Ascension → Art → Open unit showcase** for [all 144 variants](../../Review/Production/Gallery/README.md). Check the transitions between ranks I through IV, then cycle the mesh levels with L.
3. Use the [playtest guide](../../Docs/M1B/SYSTEMS.md) to inspect the same founder in different professions. A role change must retain the portrait, sealed cargo, progression and current person ID.
4. When updating meshes, keep the reference and prompt record in [production sources](../../Docs/Production/PROMPTS.md) and update the matching rows in [unit status](../../UNIT_ASSET_STATUS.md).
