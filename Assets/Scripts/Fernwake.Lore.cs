public sealed partial class Fernwake
{
    static readonly string[] Chapters={"The falling lake","The breathing wood","A borrowed sky","The price of light","The reply"};
    static readonly string[] Titles={
        "The clasp","The first rain","A house with roots","The drowned road","A bell without a tongue",
        "The law of weight","Eighteen coins","The night shift","Names in the ice","A sky for two"
    };
    string Inscription(int i)
    {
        if(i==0)return Words.Pair("The lake had no shore. It curved around a moon small enough to cross on foot. Ten stone leaves slept beneath the amber.\n\nBrass clasp  /  Asha · Four years ago\nTwo short, one long. Sleep well, little star.","湖没有岸。它绕过一颗步行就能走遍的卫星。十片石页在琥珀中沉睡。\n\n黄铜书扣投影  /  阿莎 · 四年前\n两短一长。晚安，小星星。");
        if(i==4)return Words.Pair("When one mountain moves, the silent bell answers.\n\nClasp · I know this tune. Mum hummed it over her charts. The gate counts are a separate key.","山动，无舌钟自鸣。\n\n书扣投影 · 妈妈画图时总哼这支曲子。门上的星数是另一套密码。");
        string line=LeafText(i);
        if(i is 5 or 6 or 7)return Words.Pair("Brass clasp  /  Field record\n"+line,"黄铜书扣投影  /  调查记录\n"+Words.Zh(line));
        return line;
    }
    string LeafText(int i)=>i switch
    {
        1=>"We were born in the wind. Each of us was a pattern of pressure. Our youngest children took a century to sing their names.\n\nWhen the second sun began to strip our sky away, we called out. Beyond the dark someone heard. The answer arrived as a needle of light.",
        2=>"A root drinks twice. Once from rain, once from the old pressure caught in the stone. We grew our houses around the mouths of the vents. Some evenings the rafters sing.\n\nA child asked me to mend a leak. When I reached the roof I found a new flower, crying salt.",
        3=>"Below the guardian's feet, we sweep the streets with our tails. My great-grandmother once walked them. Her windows are our nurseries.\n\nFollow the cold current west. The waterfall hides a hall of tuning stones. Stand by the great wheel and let it hear you.",
        5=>"When a mountain rises, the burden passes down through the seam. A thousand miles below the court, an ember sinks.\n\nMaster Jian pressed one maple leaf into the old imperial register. In the space between them he wrote, ‘Ask the ground to remember you.’",
        6=>progress.bargains==1?"Kos erased the price. In the space it left he wrote the names of the children sleeping over the vents. His youngest was one of them.\n\nInside the folded receipt you find a rubbing of the Board's seal. Its seven lines match the scars in your clasp.":"The coin slipped from his hand. A second coin rang out beneath the counter. The shop was wired to the Board's listening engine.\n\nKos put a finger to his lips and wrapped the stone in a drawing of the old generators.",
        7=>progress.gridCut?"For seven minutes the city saw the stars. On the ward roofs the nurses took turns pumping air by hand. The Board called it a fault. Sen signed her own name and yours.\n\nUnder the dead dynamo, the stone kept singing.":"The canal gates opened. From the garden terraces to the coast, a hundred wheels began to turn. The hospital lights never flickered.\n\nSen sent the design to every harbour. The Board lost its monopoly before dawn.",
        8=>"The beam made the air remember its own shape. Dust gathered along its seams until there were mountains. For a million years the ocean fell as rain.\n\nWe did not vanish. We were the shape the dust gathered around. We are your ground. We are still here.",
        _=>!Revealed?"":progress.ending==1?"Send the reply. It was the book that lit the sky. The Sounders left us one last gift. Its plans are here, engraved across the ten backs of the leaves.\n\nA light crosses the dark. Another answers. Through the clasp, Asha laughs. ‘Did you see it too?’":"Keep the line open. Asha counts to three. This time another voice counts with her. It takes a long time to finish the last note.\n\nThe same pages that once lit our sky join into the hull of a ship. There will be time to build it together."
    };
    string Lesson(int i)=>i switch
    {
        0=>"Echo   /   G",
        1=>"Translation   /   G near old stone",
        2=>"Bloom   /   G opens the canopy",
        3=>"Tide swimming   /   Hold Shift",
        4=>"Gate music   /   Seek Master Jian",
        5=>"Flight   /   T, Space, Q and Shift",
        6=>"A witness from Seven Wells",
        7=>progress.gridCut?"The Board has your name":"Meridian has an independent grid",
        8=>"The guardian's testimony",
        _=>!Revealed?Words.Pair("A blank page","空白的石页"):progress.ending==1?"A reply has left Neral":"Asha's line remains open"
    };
    string Conversation()
    {
        if(response.Length>0)return response;
        if(NewSpeech() is string speech)return speech;
        if(ReadLeaf(encounter))return encounter switch{
            2=>"The houses are singing again. Ring the clasp with G to hear the flowers answer.",
            3=>"The great ray has stopped circling. I think she was looking for a way home.",
            5=>"Keep the horizon steady. The instruments above the eastern peak are waiting.",
            6=>progress.bargains==1?"My little one is safe. Tell Tavi I owe him the roof over our heads.":"If anyone asks, you were buying saffron.",
            7=>progress.gridCut?"We kept every patient breathing. Next time we build the reserve first.":"The gardens are sending us power. I put your mother's name on the switch.",
            8=>"My oath was to the people of this planet. Now I know how many there are.",
            9=>progress.ending==1?"You sent it. Look beyond the gold rings, just above the horizon.":"I'm still here. I can wait while you see the rest of our home.",
            _=>"The inscription now lives in the stone binding. You can read it again."};
        return encounter switch
        {
            0=>"Four years ago your mother Asha vanished on a survey flight. Now a stone has fallen out of the sky. The brass clasp she left you fits its broken edge.\n\n“Little star? If you hear this, keep the Board away from the book.”",
            1=>progress.translated?"A channel runs from each seal to the stone. Three sounds still linger in the air. Press the seals in the order the clasp revealed.":"The carvings are worn smooth. Your brass clasp vibrates against your palm. Try an echo beside the lock.",
            2=>progress.blooms==7?"There! My daughter just lit the lamp in the tallest cap. Take this leaf. Asha told us someone would come with the other half of the clasp.":"Our houses breathe through flowers along this path. Since the rain, three have closed. Wake them with an echo. Please. The little ones are still inside.",
            3=>progress.currentGate==3?"You listened to the current, even when it turned away from the shrine. I'll teach you to swim with it. Take the page our young found inside a lens.":"The Board dredged our nurseries for this stone. Before I trust you, follow the three currents in order. Swim through each ring, then return to me.",
            4=>sequence==0?"Walk north from the southern gate. How many stars were on the first arch? Press G for the bell clue, then choose 1, 2 or 3.":
                sequence==1?"The first gate answers. How many stars were on the middle gate? Choose the matching number below.":"The second gate answers. Choose the number of stars on the last gate, nearest the shrine.",
            5=>(progress.leaves&31)!=31?NextLeaf==4?"Sayo has the fifth leaf in Petalfall. Count the stars on the three gates from south to north, then speak to her. Bring the leaf back for your first flight.":
                $"Before I can teach you to fly, bring me the first five leaves. Find leaf {NextLeaf+1} at {Stations[NextLeaf].place} next.":"The court forbids a child to fly. Fortunately I have retired. Rise beside the bridge to our northern bell and pass through three golden circles. I'll take the blame.",
            6=>"Eighteen coins for this stone. Or tell me the truth about Sporelight. The Board says its vents are dead. My daughter lives under one of those roofs.",
            7=>Day>=6 && Day<19?"The Board owns this floor until sunset. Come back on my shift, after the neon comes on.":progress.backup?"The garden dynamo is online. You found my grandmother's design! I can take the page out without cutting the ward lights.":"The page powers the hospital. I could pull it now. The nurses have hand pumps. Or wake the old dynamo with G at the top of the Hanging Gardens.",
            8=>!ReadLeaf(6)||!ReadLeaf(7)?"You sound like Asha. Before I open the ice, bring proof from the dealer at Seven Wells and the engineer in Meridian.":progress.listened?"So you heard her in the Singing Vault. She is beneath us, charting the living sky inside the stone. I tried to stop her.":"I swore to keep that book in pieces. It holds a plan to peel the ground away. Prove that Asha sent you and I will let you see it.",
            _=>LeafCount<9?"Nine stones must agree before the lens can focus. Look for the broken edges in your book.":"I heard you, little star. The book broke on purpose. Each shore had to agree to answer. The diagram Vey fears is a ship, and we have one pulse of power. Send our reply or keep talking to me. Either way, I am so proud of you."
        };
    }
    string[] Options()
    {
        int id=encounter;
        if(NewOptions() is string[] options)return options;
        if(ReadLeaf(id))return new[]{"Read again"};
        return id switch
        {
            0=>new[]{"Fit the clasp"},
            1=>progress.translated?new[]{"Star","Reed","Tide"}:new[]{"Listen outside"},
            2=>new[]{progress.blooms==7?"Take the leaf":"Find the flowers"},
            3=>new[]{progress.currentGate==3?"Learn the tide":"Enter the current"},
            4=>new[]{"One star","Two stars","Three stars"},
            5=>new[]{(progress.leaves&31)==31?"Begin the lesson":NextLeaf==4?"Track Sayo in Petalfall":"Track the missing leaf"},
            6=>new[]{"Tell Tavi's story","Pay 18 coins"},
            7=>Day>=6 && Day<19?new[]{"Wait outside"}:progress.backup?new[]{"Switch the supply"}:new[]{"Find the dynamo","Cut power now"},
            8=>!ReadLeaf(6)||!ReadLeaf(7)?new[]{"Seek witnesses"}:progress.listened?new[]{"Play the echo"}:new[]{"Show the seal","Show the clasp"},
            _=>LeafCount<9?new[]{"Find the leaves"}:new[]{"Send a reply","Stay on the line"}
        };
    }
}
