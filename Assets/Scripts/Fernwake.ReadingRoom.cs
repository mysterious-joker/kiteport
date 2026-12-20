using static Words;

public sealed partial class Fernwake
{
    void LibraryLedger()
    {
        progress.libraryLoan=true;
        LogEvent("library.loan",16,0,"Mum renewed The Swan Who Lost the Lake for me seven times. Her sketch puts its beak to the right, just above the water.",
            "妈妈替我续借了七次《找不到湖的天鹅》。她画的天鹅嘴朝右，刚刚露出水面。");
        Save();
        Ask(Pair("Behind the index cards","索引卡背面"),Pair(
            "Seven renewals of The Swan Who Lost the Lake, all signed Asha. Under my thumbprint, Mum drew a swan swimming to the right. “Upstairs, make the stars swim the same way.”",
            "《找不到湖的天鹅》续借了七次，每次都是阿莎签的名。我的指印下面，妈妈画了一只往右游的天鹅。「上楼去，让星星也这样游。」"),null);
    }

    void LibrarySky()
    {
        var title=Pair("The Swan Who Lost the Lake","找不到湖的天鹅");
        if(progress.librarySky)
        {
            Ask(title,Pair("“It was so dark I couldn’t see the way home. So you lit every window.” Mum had drawn our little house in the margin. The light upstairs was mine.",
                "「夜太黑了，我看不见回家的路。于是你把每扇窗都点亮了。」妈妈在页边画了咱们家。楼上亮着灯的那一扇，是我的。"),null);
            return;
        }
        Ask(title,progress.libraryLoan?
            Pair("A familiar crooked neck. Which way did Mum draw the swan in the ledger?","这道弯弯的脖子好眼熟。妈妈在借阅簿上画的天鹅，朝哪边游？"):
            Pair("A tiny brass swan is set into the wheel. Its two stops point left and right. A strip of paper says “See the sketch in the ledger downstairs.”",
                "星盘上嵌着一只黄铜天鹅，可以往左转，也可以往右转。纸条上写着「请看楼下借阅簿里的插画」。"),i=>{
                if(i==0){Notice(Pair("The pin slips out. Check the swan under the thumbprint downstairs.","锁销滑出来了。再看看楼下指印旁的天鹅。"));return;}
                progress.librarySky=true;
                bay.ShowReadersSky(true);
                Chime();
                LogEvent("library.sky",16,0,"The swan spread its wings across the gallery. The stars lit up like the windows on our street.",
                    "天鹅在回廊里展开双翅。星星一颗颗亮起来，像我家那条街上的窗户。");
                Save();
                Notice(Pair("The swan spreads its wings. Read the last line on the rim with E.","天鹅展开双翅。按 E 读星盘边缘的最后一行。"));
            },Pair("Beak to the left","嘴朝左"),Pair("Beak to the right","嘴朝右"));
    }

    void LibraryReturns()
    {
        Ask(Pair("The return cart","还书车"),Pair("Two books with matching tea stains. Edda has tucked a scrap of the other one into each.",
            "两本书上各有半圈茶渍。埃达把它们的书签对调了。"),i=>{
            if(i==0)Ask(Pair("Rules for a Young Ferryman","小摆渡人的守则"),
                Pair("“Fog eats distances. If you hear a child on the far bank, tie up and call back. A mother once waited here all night for a voice that turned out to be her own.”",
                    "「雾会把远近吃掉。若听见对岸有孩子喊你，先把船系好，再回话。有位母亲在这里等了一整夜，天亮才知道，那是她自己的回声。」"),null);
            else Ask(Pair("Plans for the New Square","新广场营造图"),
                Pair("Four copper swans for the winds, twelve streams for the hours. In the corner a floury fingerprint and a complaint from the bakers. “Please move the south bird. It rains on the loaves.”",
                    "四只铜天鹅守着四方，十二道水流数着时辰。图角沾着面粉，面包师们在旁边写道：「请把南边那只挪一挪，面包天天淋雨。」"),null);
        },Pair("A ferryman’s rules","摆渡人的守则"),Pair("Plans for the square","广场营造图"));
    }

    void TurnSluice()
    {
        progress.millClosed=!progress.millClosed;
        bay.CrownSluice(!progress.millClosed);
        Save();
        Notice(progress.millClosed?Pair("The wheel slows to a stop. The council ledger is opposite.","水车慢慢停了下来。对面桌上摊着议事录。"):
            Pair("Water reaches the paddles again.","水流又推动了轮叶。"));
    }
    void MinutesOfCouncil()
    {
        LogEvent("hall.minutes",16,0,"The millers gave up an hour of water each morning so the gardens could drink.",
            "磨坊每天清晨把一个钟头的水让给花园。");
        Save();
        Ask(Pair("Minutes of a dry summer","旱年夏季议事录"),
            Pair("The gardeners asked for water at dawn. The millers brought a little working wheel. When it stopped the bakers understood. From then on the gardens got the first hour and the first loaf came out at nine.",
                "园丁们想在清晨引水。磨坊主带来一架小水车。轮子一停，面包师们就明白了。从那天起，头一个钟头的水归花园，每天第一炉面包改在九点出炉。"),null);
    }
    void TownCharter()
    {
        Ask(Pair("The charter of Aurelia","奥蕾莉亚宪章"),
            Pair("“Leave the middle aisle free. A child bringing news of the river shall have as straight a path to the Crown as any lord.” The lower half is covered in small muddy handprints.",
                "「正中长廊不得设座。哪怕是个来报水情的孩子，也该和公爵一样，直走到王座前。」下半页全是沾着泥的小手印。"),null);
    }
}
