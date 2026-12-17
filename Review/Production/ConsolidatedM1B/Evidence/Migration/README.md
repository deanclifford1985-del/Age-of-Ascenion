# Crownmere save migration controls

The [save regression](../../../../../Assets/LivingSettlement/Editor/QAServiceSaves.cs) reads these prepared saves directly. Keep the folder in the same project-relative location when running Editor or standalone checks.

| Format | Sample | Expected behavior |
|---|---|---|
| V2 | [Two original bank pairs](../Service/Legacy2A.txt) and [cleared trees](../Service/Legacy2B.txt) | Preserve household counts, stump state, cargo and payment. |
| V3 | [Two bank imports](../Service/Legacy3.txt) | Preserve food XP and pay the in-flight load once. |
| V4 | [Ten test saves](V4) | Carrying, training, in reserve, returned to work, or a previous graduate buried in history on each bank. Keep the labor record, attribute baseline and reservation. Restore prior military service without adding a bonus or timer. |
| V5 | [Windows mid-lock save](V5/West-Locked.json) | Preserve eight carried wood, new practice and 150 seconds left on a 300-second commitment. |
| V6 | [45 checks](../Service/ServiceSaves.txt) | Reject missing ledgers. Reopen the backup one tick before graduation. Replaying produces the same receipt and fee. |

[Generator.cs](Generator.cs) ran against the [V4 source](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/2c987a07276392a645ded934b65dc601816fab15). It prepares controlled stocks and visibility for migration coverage. The V5 save came from a synthetic playthrough of the [commitment player](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/cc0a9b003478439aa307137b781dd56bc0f8a5a8). These files contain game test data only.

The current writer uses a separate `Crownmere-v6` folder and an atomic replacement with a backup. The load path looks in earlier formats only when no current file exists. The tests preserve the old source files, reject malformed current data, flag ambiguous service history for review and grant no retroactive award.
