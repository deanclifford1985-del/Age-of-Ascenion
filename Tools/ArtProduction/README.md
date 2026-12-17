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
