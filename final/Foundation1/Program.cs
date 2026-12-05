using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Insanely Cold, Insanely Bright: X-Ray Free Electron Laser","Scott Manley",4740);
        video1.AddComments([new Comment("@Kaiasky","It's gotta be a weird experience having a YouTube channel for long enough that the kids who grew flying to the mun on your tutorials are now postdocs and profs."),
            new Comment("@xlynx9","I love how they have one of the world's most powerful lasers but their pointing device is two wooden sticks held together with electrical tape."),
            new Comment("@puddletrooper","I had not realized the degree of complexity of this thing. My layman's view was \"you have a vacuum tube, pump in some energy to make the electrons go faster, add\n\t\tsome magnets here and there, how hard could it be?\"  Well ... Ummm ...")]);

        Video video2 = new Video("Borderline: What to Look for Early", "Hannah Spier, MD" ,1142);
        video2.AddComments([new Comment("@aethylwulfeiii6502","So BPD sounds like a toddler in an adult body."),
            new Comment("@ezdeezytube","that humanization of pets drove me crazy! Thank you for mentioning it!"),
            new Comment("@ellenroehl6022","Pets are not children. My dog has never asked to watch Frozen 47 days in a row.")]);
        
        Video video3 = new Video("6-Hour | EvE Online Ambient Music", "Viktor Sebők", 21493);
        video3.AddComments([new Comment("@innreyto","22 years later.... Requiem for my youth."),
            new Comment("@Asdayasman","\"Skill training completed.\" Anyone remember setting a long skill training before you went to bed?"),
            new Comment ("@JP48988","\"Warp Drive Active\"")]);
        
        Video video4 = new Video("The Euler Disc Is The Wrong Shape","Steve Mould", 1201);
        video4.AddComments([new Comment("@matheusboaron_","while michael is able to stay perfectly silent, steve is able to stay perfectly unsilent"),
            new Comment("@BearJoyner","I'm loving the new catchphrase. \"But given that I'm subltely framing your expectations, we should probably wait and see\""),
            new Comment("@AvicAcid","If all of YouTube was this chill I think humanity might be saved")]);

        List<Video> vids = new List<Video>([video1,video2,video3,video4]);

        foreach (Video vid in vids)
        {
            vid.DisplayVideo();
            Console.WriteLine("\n\n");
        }
    }
}