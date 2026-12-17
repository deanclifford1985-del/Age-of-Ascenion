# Founder identity in Crownmere

The [Crownmere interface](../CrownmereUI/README.md) opens with illustrated portraits. Choose **Menu → Portraits** to use the original renders shown here. Both sets follow the same persistent IDs.

The five portraits are 192 × 192 Unity camera renders of the actual civilian rigs. Each follows a persistent person ID. A change of job swaps the model or dyed clothing, tools, animation state and cargo sockets under the same actor. The roster and inspector retain the same portrait and command path.

| Ada | Bram | Cora | Edric | Linn |
| --- | --- | --- | --- | --- |
| ![Founder 1](../../../Assets/LivingSettlement/Resources/Founders/1.png) | ![Founder 2](../../../Assets/LivingSettlement/Resources/Founders/2.png) | ![Founder 3](../../../Assets/LivingSettlement/Resources/Founders/3.png) | ![Founder 4](../../../Assets/LivingSettlement/Resources/Founders/4.png) | ![Founder 5](../../../Assets/LivingSettlement/Resources/Founders/5.png) |

![Five people working](02-Construction.png)

* [Start](01-Founders.png) shows five idle people, B02 and its stores. [Delivery](03-Delivery.png) shows B06 receiving wood. [Career](04-Career.png) records the same person across a swap.
* [30 Game view checks](Playtest.txt) passed at 1920 × 1080. Unity reported no current errors or warnings. The previous [construction test](../Command/Results.txt) also covered save, reuse, loss of storage and refunds.
* Recreate the portraits with **Ascension → Art → Capture founder portraits**. The separate actors prevent stale skinning buffers in consecutive same-frame camera requests. Shared faces remain recognizable as related sculpts, particularly on the three men. The current approach combines stature, hair, complexion, pins and headwear. A unique head sculpt for every person would be a further refinement.
